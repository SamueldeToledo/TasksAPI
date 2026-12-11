<script setup lang="ts">
import { computed, onMounted, onUnmounted, reactive, ref } from 'vue'
import {
  ApiError,
  clearSession,
  createContact,
  deleteContact as apiDeleteContact,
  getStoredUser,
  getToken,
  listContacts,
  login,
  register,
  saveSession,
  updateContact,
} from './services/api'
import ContactDialog from './components/ContactDialog.vue'
import ContactFilters from './components/ContactFilters.vue'
import ContactsTable from './components/ContactsTable.vue'
import PaginationControls from './components/PaginationControls.vue'
import type { ContactPageChange } from './components/PaginationControls.vue'
import type { Contact, ContactPage, ContactPayload, ContactUpdate } from './types/contact'

const token = ref(getToken())
const currentUser = ref(getStoredUser())
const authMode = ref<'login' | 'register'>('login')
const authForm = reactive({ nome: '', senha: '' })
const authBusy = ref(false)
const authFeedback = ref('')
const authFeedbackIsError = ref(false)

const filters = reactive({ nome: '', email: '', telefone: '' })
const pageSize = ref(10)
const currentPage = ref(1)
const pageResult = ref<ContactPage | null>(null)
const loading = ref(false)
const dashboardError = ref('')

const modalOpen = ref(false)
const selectedContact = ref<Contact | null>(null)
const savingContact = ref(false)
const deletingId = ref<number | null>(null)
const contactFormError = ref('')

const toastMessage = ref('')
let toastTimer = 0

const contacts = computed(() => pageResult.value?.items ?? [])
const totalCount = computed(() => pageResult.value?.totalCount ?? 0)
const totalPages = computed(() => Math.max(pageResult.value?.totalPages ?? 0, 1))
const hasActiveFilters = computed(() =>
  Boolean(filters.nome.trim() || filters.email.trim() || filters.telefone.trim()),
)

function errorText(error: unknown): string {
  return error instanceof Error
    ? error.message
    : 'Ocorreu um erro inesperado. Tente novamente.'
}

function showToast(message: string): void {
  toastMessage.value = message
  window.clearTimeout(toastTimer)
  toastTimer = window.setTimeout(() => {
    toastMessage.value = ''
  }, 3200)
}

function setAuthFeedback(message: string, isError = false): void {
  authFeedback.value = message
  authFeedbackIsError.value = isError
}

function signOut(message = ''): void {
  clearSession()
  token.value = null
  currentUser.value = ''
  pageResult.value = null
  dashboardError.value = ''
  setAuthFeedback(message, Boolean(message))
}

async function loadContacts(page = 1): Promise<void> {
  currentPage.value = page
  loading.value = true
  dashboardError.value = ''

  try {
    pageResult.value = await listContacts({
      pageNumber: page,
      pageSize: pageSize.value,
      nome: filters.nome.trim(),
      email: filters.email.trim(),
      telefone: filters.telefone.trim(),
    })
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      signOut('Sua sessão expirou. Entre novamente para continuar.')
    } else {
      dashboardError.value = errorText(error)
    }
  } finally {
    loading.value = false
  }
}

function searchContacts(): void {
  void loadContacts(1)
}

function clearFilters(): void {
  filters.nome = ''
  filters.email = ''
  filters.telefone = ''
  void loadContacts(1)
}

function updateFilters(next: { nome: string; email: string; telefone: string }): void {
  filters.nome = next.nome
  filters.email = next.email
  filters.telefone = next.telefone
}

function handlePageChange(change: ContactPageChange): void {
  pageSize.value = change.pageSize
  void loadContacts(change.page)
}

function openCreateModal(): void {
  selectedContact.value = null
  contactFormError.value = ''
  modalOpen.value = true
}

function openEditModal(contact: Contact): void {
  selectedContact.value = contact
  contactFormError.value = ''
  modalOpen.value = true
}

function closeModal(): void {
  if (savingContact.value) return
  modalOpen.value = false
  contactFormError.value = ''
}

async function saveContact(payload: ContactPayload | ContactUpdate): Promise<void> {
  savingContact.value = true
  contactFormError.value = ''

  try {
    if ('id' in payload) {
      await updateContact(payload)
      modalOpen.value = false
      await loadContacts(currentPage.value)
      showToast('Contato atualizado com sucesso.')
    } else {
      await createContact(payload)
      const nextPage = Math.max(1, Math.ceil((totalCount.value + 1) / pageSize.value))
      modalOpen.value = false
      await loadContacts(nextPage)
      showToast('Contato cadastrado com sucesso.')
    }
  } catch (error) {
    contactFormError.value = errorText(error)
  } finally {
    savingContact.value = false
  }
}

async function removeContact(contact: Contact): Promise<void> {
  if (!window.confirm('Excluir o contato ' + contact.nome + '?')) return

  deletingId.value = contact.id
  dashboardError.value = ''

  try {
    await apiDeleteContact(contact.id)
    const nextPage =
      contacts.value.length === 1 && currentPage.value > 1
        ? currentPage.value - 1
        : currentPage.value
    await loadContacts(nextPage)
    showToast('Contato excluído.')
  } catch (error) {
    dashboardError.value = errorText(error)
  } finally {
    deletingId.value = null
  }
}

function initials(name: string): string {
  return name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part.charAt(0))
    .join('')
    .toUpperCase()
}

async function submitAuth(): Promise<void> {
  const nome = authForm.nome.trim()
  const senha = authForm.senha

  if (!nome || !senha) {
    setAuthFeedback('Informe seu nome de usuário e sua senha.', true)
    return
  }

  if (
    authMode.value === 'register' &&
    !/^(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$/.test(senha)
  ) {
    setAuthFeedback(
      'A senha precisa ter 8 caracteres, uma letra maiúscula, um número e um caractere especial.',
      true,
    )
    return
  }

  authBusy.value = true
  setAuthFeedback('')

  try {
    if (authMode.value === 'register') {
      await register({ nome, senha })
      authMode.value = 'login'
      authForm.senha = ''
      setAuthFeedback('Conta criada. Entre com seu nome e sua senha.')
      return
    }

    const result = await login({ nome, senha })
    if (!result.token) throw new Error('A API não retornou um token de acesso.')

    saveSession(result.token, result.nome || nome)
    token.value = result.token
    currentUser.value = result.nome || nome
    authForm.senha = ''
    await loadContacts(1)
  } catch (error) {
    setAuthFeedback(errorText(error), true)
  } finally {
    authBusy.value = false
  }
}

onMounted(() => {
  if (token.value) void loadContacts(1)
})

onUnmounted(() => {
  window.clearTimeout(toastTimer)
})
</script>

<template>
  <main v-if="!token" class="auth-layout">
    <section class="auth-story">
      <a class="brand brand-light" href="#" aria-label="Taskmanipulator">
        <span class="brand-mark">T</span>
        <span class="brand-name">taskmanipulator<span>.</span></span>
      </a>
      <div class="story-copy">
        <p class="eyebrow eyebrow-light">SUA REDE, EM HARMONIA</p>
        <h1>Boas relações começam com organização.</h1>
        <p>Reúna seus contatos em um só lugar e mantenha cada informação sempre à mão.</p>
        <div class="story-note"><span class="story-note__icon">✦</span><span>Simples para manter. Fácil de encontrar.</span></div>
      </div>
      <div class="story-orbit story-orbit--one"></div>
      <div class="story-orbit story-orbit--two"></div>
      <div class="story-footer">ESPAÇO DE TRABALHO · AMBIENTE LOCAL</div>
    </section>

    <section class="auth-panel">
      <div class="auth-card">
        <div class="brand brand-mobile"><span class="brand-mark">T</span><span class="brand-name">taskmanipulator<span>.</span></span></div>
        <p class="eyebrow">{{ authMode === 'login' ? 'BEM-VINDO DE VOLTA' : 'COMECE POR AQUI' }}</p>
        <h2>{{ authMode === 'login' ? 'Entre na sua conta' : 'Crie sua conta' }}</h2>
        <p class="auth-description">
          {{ authMode === 'login' ? 'Acesse seu espaço para continuar cuidando dos seus contatos.' : 'Crie seu acesso para começar a organizar sua rede.' }}
        </p>

        <div class="auth-switch" role="tablist" aria-label="Acesso">
          <button type="button" role="tab" :aria-selected="authMode === 'login'" :class="{ 'is-active': authMode === 'login' }" @click="authMode = 'login'; setAuthFeedback('')">Entrar</button>
          <button type="button" role="tab" :aria-selected="authMode === 'register'" :class="{ 'is-active': authMode === 'register' }" @click="authMode = 'register'; setAuthFeedback('')">Criar conta</button>
        </div>

        <form class="auth-form" @submit.prevent="submitAuth">
          <label class="field">
            <span>Nome de usuário</span>
            <span class="input-wrap">
              <input v-model.trim="authForm.nome" autocomplete="username" placeholder="Seu nome" required />
            </span>
          </label>
          <label class="field">
            <span>Senha</span>
            <span class="input-wrap">
              <input v-model="authForm.senha" type="password" :autocomplete="authMode === 'login' ? 'current-password' : 'new-password'" placeholder="Sua senha" required />
            </span>
          </label>
          <p v-if="authMode === 'register'" class="field-hint">Use pelo menos 8 caracteres, uma maiúscula, um número e um caractere especial.</p>
          <p v-if="authFeedback" class="feedback" :class="{ 'feedback-error': authFeedbackIsError }" role="status">{{ authFeedback }}</p>
          <button class="button button-primary button-wide" type="submit" :disabled="authBusy">
            {{ authBusy ? 'Aguarde...' : authMode === 'login' ? 'Entrar' : 'Criar conta' }}
            <span v-if="!authBusy" aria-hidden="true">→</span>
          </button>
        </form>
        <p class="auth-footnote">Conexão local protegida pela sua API <span class="status-dot"></span></p>
      </div>
    </section>
  </main>

  <div v-else class="app-shell">
    <aside class="sidebar">
      <a class="brand brand-light sidebar-brand" href="#" aria-label="Taskmanipulator">
        <span class="brand-mark">T</span><span class="brand-name">taskmanipulator<span>.</span></span>
      </a>
      <div class="sidebar-label">WORKSPACE</div>
      <nav class="sidebar-nav" aria-label="Navegação principal">
        <div class="nav-item nav-item-active">
          <span aria-hidden="true">◎</span>
          <span>Contatos</span><span class="nav-count">{{ totalCount }}</span>
        </div>
      </nav>
      <div class="sidebar-bottom">
        <div class="local-status"><span class="status-dot"></span><span><strong>Ambiente local</strong><small>API de desenvolvimento</small></span></div>
        <button class="logout-button" type="button" @click="signOut()">Sair da conta</button>
      </div>
    </aside>

    <main class="workspace">
      <header class="topbar">
        <div class="breadcrumbs"><span>Workspace</span><b>/</b><strong>Contatos</strong></div>
        <div class="user-menu">
          <div class="user-avatar">{{ initials(currentUser || 'U') }}</div>
          <div class="user-copy"><strong>{{ currentUser || 'Usuário' }}</strong><span>Administrador</span></div>
          <button class="logout-mobile" type="button" title="Sair" aria-label="Sair da conta" @click="signOut()">Sair</button>
        </div>
      </header>

      <section class="page-intro">
        <div>
          <p class="eyebrow">SEU ESPAÇO DE RELACIONAMENTO</p>
          <h1>Seus contatos<span>.</span></h1>
          <p class="page-subtitle">Tudo importante sobre as pessoas da sua rede, em um só lugar.</p>
        </div>
        <button class="button button-primary add-button" type="button" @click="openCreateModal">+ Novo contato</button>
      </section>

      <section class="metrics-grid" aria-label="Resumo dos contatos">
        <article class="metric-card">
          <div class="metric-topline"><span class="metric-icon metric-icon-green">◎</span><span class="metric-label">TOTAL CADASTRADO</span></div>
          <strong class="metric-value">{{ totalCount }}</strong><span class="metric-caption">contatos encontrados</span>
        </article>
        <article class="metric-card">
          <div class="metric-topline"><span class="metric-icon metric-icon-lilac">▤</span><span class="metric-label">NESTA PÁGINA</span></div>
          <strong class="metric-value">{{ contacts.length }}</strong><span class="metric-caption">registros exibidos</span>
        </article>
        <article class="metric-card metric-card-page">
          <div class="metric-topline"><span class="metric-icon metric-icon-peach">▤</span><span class="metric-label">PÁGINA ATUAL</span></div>
          <strong class="metric-value">{{ currentPage }} <small>de {{ totalPages }}</small></strong><span class="metric-caption">consulta paginada no servidor</span>
        </article>
      </section>

      <ContactFilters
        :model-value="filters"
        @search="searchContacts"
        @clear="clearFilters"
        @update:model-value="updateFilters"
      />

      <section class="contacts-section">
        <div class="section-heading">
          <div><p class="eyebrow">SUA LISTA</p><h2>Contatos <span class="count-pill">{{ totalCount }}</span></h2></div>
        </div>

        <div v-if="dashboardError" class="dashboard-alert" role="alert">
          <span>{{ dashboardError }}</span>
          <button type="button" class="text-button" @click="loadContacts(currentPage)">Tentar novamente</button>
        </div>

        <ContactsTable
          :contacts="contacts"
          :loading="loading"
          :has-filters="hasActiveFilters"
          @create="openCreateModal"
          @clear-filters="clearFilters"
          @edit="openEditModal"
          @remove="removeContact"
        />
        <PaginationControls
          v-if="!loading && totalCount > 0"
          :current-page="currentPage"
          :page-size="pageSize"
          :total-count="totalCount"
          @change="handlePageChange"
        />
        <p class="api-caption"><span class="status-dot"></span>Dados consultados em tempo real na API local</p>
      </section>
    </main>

    <Transition name="toast">
      <div v-if="toastMessage" class="toast-message" role="status"><span class="toast-check">✓</span>{{ toastMessage }}</div>
    </Transition>

    <ContactDialog
      :visible="modalOpen"
      :contact="selectedContact"
      :saving="savingContact"
      :server-error="contactFormError"
      @close="closeModal"
      @save="saveContact"
    />
  </div>
</template>
