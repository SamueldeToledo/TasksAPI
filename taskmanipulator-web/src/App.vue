<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import {
  ApiError,
  clearSession,
  createContact,
  deleteContact,
  getStoredUser,
  getToken,
  listContacts,
  login,
  register,
  saveSession,
  updateContact,
} from './services/api'
import type { Contact, ContactPage, ContactPayload } from './types/contact'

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
const savingContact = ref(false)
const deletingId = ref<number | null>(null)
const formError = ref('')
const contactForm = reactive({
  id: null as number | null,
  nome: '',
  email: '',
  telefone: '',
})

const toastMessage = ref('')
let toastTimer = 0

const contacts = computed(() => pageResult.value?.items ?? [])
const totalCount = computed(() => pageResult.value?.totalCount ?? 0)
const totalPages = computed(() => Math.max(pageResult.value?.totalPages ?? 0, 1))
const isEditing = computed(() => contactForm.id !== null)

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

function changePageSize(): void {
  void loadContacts(1)
}

function openCreateModal(): void {
  contactForm.id = null
  contactForm.nome = ''
  contactForm.email = ''
  contactForm.telefone = ''
  formError.value = ''
  modalOpen.value = true
}

function openEditModal(contact: Contact): void {
  contactForm.id = contact.id
  contactForm.nome = contact.nome
  contactForm.email = contact.email
  contactForm.telefone = contact.telefone
  formError.value = ''
  modalOpen.value = true
}

function closeModal(): void {
  if (savingContact.value) return
  modalOpen.value = false
  formError.value = ''
}

function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
}

function isValidBrazilianPhone(phone: string): boolean {
  return /^(?:\+?55\s?)?\(?[1-9]\d\)?\s?(?:9\d{4}|[2-5]\d{3})-?\d{4}$/.test(phone)
}

async function saveContact(): Promise<void> {
  const nome = contactForm.nome.trim()
  const email = contactForm.email.trim()
  const telefone = contactForm.telefone.trim()

  if (!nome || !email || !telefone) {
    formError.value = 'Preencha nome, e-mail e telefone.'
    return
  }
  if (!isValidEmail(email)) {
    formError.value = 'Digite um e-mail válido.'
    return
  }
  if (!isValidBrazilianPhone(telefone)) {
    formError.value = 'Use um telefone brasileiro válido, por exemplo (11) 91234-5678.'
    return
  }

  savingContact.value = true
  formError.value = ''

  try {
    if (contactForm.id === null) {
      await createContact({ nome, email, telefone } satisfies ContactPayload)
      const nextPage = Math.max(
        1,
        Math.ceil((totalCount.value + 1) / pageSize.value),
      )
      modalOpen.value = false
      await loadContacts(nextPage)
      showToast('Contato cadastrado com sucesso.')
    } else {
      await updateContact({ id: contactForm.id, nome, email, telefone })
      modalOpen.value = false
      await loadContacts(currentPage.value)
      showToast('Contato atualizado com sucesso.')
    }
  } catch (error) {
    formError.value = errorText(error)
  } finally {
    savingContact.value = false
  }
}

async function removeContact(contact: Contact): Promise<void> {
  if (!window.confirm('Excluir o contato ' + contact.nome + '?')) return

  deletingId.value = contact.id
  dashboardError.value = ''

  try {
    await deleteContact(contact.id)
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

function avatarTone(id: number): string {
  return 'tone-' + (id % 4)
}

function formatDate(value?: string | null): string {
  if (!value) return '—'
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return '—'
  return new Intl.DateTimeFormat('pt-BR').format(date)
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
              <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="8" r="3.5"></circle><path d="M5 20c.7-3.3 3.1-5 7-5s6.3 1.7 7 5"></path></svg>
              <input v-model.trim="authForm.nome" autocomplete="username" placeholder="Seu nome" required />
            </span>
          </label>
          <label class="field">
            <span>Senha</span>
            <span class="input-wrap">
              <svg viewBox="0 0 24 24" aria-hidden="true"><rect x="4.5" y="10" width="15" height="10" rx="2"></rect><path d="M8 10V7a4 4 0 0 1 8 0v3"></path></svg>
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
          <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="9" cy="8" r="3"></circle><path d="M3.5 20c.4-3.2 2.2-4.8 5.5-4.8 1.5 0 2.7.3 3.6.9M16 8h5M16 12h5M16 16h5"></path></svg>
          <span>Contatos</span><span class="nav-count">{{ totalCount }}</span>
        </div>
      </nav>
      <div class="sidebar-bottom">
        <div class="local-status"><span class="status-dot"></span><span><strong>Ambiente local</strong><small>API de desenvolvimento</small></span></div>
        <button class="logout-button" type="button" @click="signOut()">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M10 5H5v14h5M14 8l4 4-4 4M8 12h10"></path></svg>Sair da conta
        </button>
      </div>
    </aside>

    <main class="workspace">
      <header class="topbar">
        <div class="breadcrumbs"><span>Workspace</span><b>/</b><strong>Contatos</strong></div>
        <div class="user-menu">
          <div class="user-avatar">{{ initials(currentUser || 'U') }}</div>
          <div class="user-copy"><strong>{{ currentUser || 'Usuário' }}</strong><span>Administrador</span></div>
          <button class="logout-mobile" type="button" title="Sair" aria-label="Sair da conta" @click="signOut()">↗</button>
        </div>
      </header>

      <section class="page-intro">
        <div><p class="eyebrow">SEU ESPAÇO DE RELACIONAMENTO</p><h1>Seus contatos<span>.</span></h1><p class="page-subtitle">Tudo importante sobre as pessoas da sua rede, em um só lugar.</p></div>
        <button class="button button-primary add-button" type="button" @click="openCreateModal">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 5v14M5 12h14"></path></svg>Novo contato
        </button>
      </section>

      <section class="metrics-grid" aria-label="Resumo dos contatos">
        <article class="metric-card">
          <div class="metric-topline"><span class="metric-icon metric-icon-green"><svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="9" cy="8" r="3"></circle><path d="M3.5 20c.4-3.2 2.2-4.8 5.5-4.8 3.2 0 5 1.6 5.5 4.8M17 8h4M17 12h4"></path></svg></span><span class="metric-label">TOTAL CADASTRADO</span></div>
          <strong class="metric-value">{{ totalCount }}</strong><span class="metric-caption">contatos encontrados</span>
        </article>
        <article class="metric-card">
          <div class="metric-topline"><span class="metric-icon metric-icon-lilac"><svg viewBox="0 0 24 24" aria-hidden="true"><rect x="4" y="4" width="16" height="16" rx="3"></rect><path d="M8 9h8M8 13h5"></path></svg></span><span class="metric-label">NESTA PÁGINA</span></div>
          <strong class="metric-value">{{ contacts.length }}</strong><span class="metric-caption">registros exibidos</span>
        </article>
        <article class="metric-card metric-card-page">
          <div class="metric-topline"><span class="metric-icon metric-icon-peach"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M5 5h14v14H5zM9 9h6M9 12h6M9 15h3"></path></svg></span><span class="metric-label">PÁGINA ATUAL</span></div>
          <strong class="metric-value">{{ currentPage }} <small>de {{ totalPages }}</small></strong><span class="metric-caption">consulta paginada no servidor</span>
        </article>
      </section>

      <section class="filter-card">
        <div class="filter-heading"><div><h2>Encontre alguém</h2><p>Filtre sua lista por nome, e-mail ou telefone.</p></div><button class="text-button clear-button" type="button" @click="clearFilters">Limpar filtros</button></div>
        <form class="filter-form" @submit.prevent="searchContacts">
          <label class="filter-field"><span>Nome</span><input v-model.trim="filters.nome" placeholder="Ex.: Ana Costa" /></label>
          <label class="filter-field"><span>E-mail</span><input v-model.trim="filters.email" inputmode="email" placeholder="nome@empresa.com" /></label>
          <label class="filter-field"><span>Telefone</span><input v-model.trim="filters.telefone" type="tel" placeholder="(11) 91234-5678" /></label>
          <button class="button button-dark search-button" type="submit"><svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="10.8" cy="10.8" r="6.8"></circle><path d="m16 16 4.5 4.5"></path></svg>Buscar</button>
        </form>
      </section>

      <section class="contacts-section">
        <div class="section-heading">
          <div><p class="eyebrow">SUA LISTA</p><h2>Contatos <span class="count-pill">{{ totalCount }}</span></h2></div>
          <label class="page-size"><span>Exibir</span><select v-model.number="pageSize" @change="changePageSize"><option :value="10">10</option><option :value="20">20</option><option :value="50">50</option></select><span>por página</span></label>
        </div>

        <div v-if="dashboardError" class="dashboard-alert" role="alert"><span>{{ dashboardError }}</span><button type="button" class="text-button" @click="loadContacts(currentPage)">Tentar novamente</button></div>
        <div class="table-card">
          <div v-if="loading" class="empty-state"><span class="loader"></span><strong>Buscando contatos...</strong><p>Aguarde enquanto consultamos a API.</p></div>
          <div v-else-if="contacts.length === 0" class="empty-state">
            <span class="empty-icon"><svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="9" cy="8" r="3"></circle><path d="M3.5 20c.4-3.2 2.2-4.8 5.5-4.8M16 8h5M16 12h5"></path></svg></span>
            <strong>{{ totalCount === 0 ? 'Sua lista começa aqui' : 'Nenhum resultado encontrado' }}</strong>
            <p>{{ totalCount === 0 ? 'Cadastre o primeiro contato ou ajuste seus filtros.' : 'Tente outro nome, e-mail ou telefone.' }}</p>
            <button v-if="totalCount === 0" class="button button-primary" type="button" @click="openCreateModal">Cadastrar contato</button>
            <button v-else class="text-button" type="button" @click="clearFilters">Limpar busca</button>
          </div>
          <div v-else class="table-scroll">
            <table>
              <thead><tr><th>CONTATO</th><th>TELEFONE</th><th>CADASTRADO EM</th><th class="actions-heading">AÇÕES</th></tr></thead>
              <tbody>
                <tr v-for="contact in contacts" :key="contact.id">
                  <td><div class="contact-cell"><span class="contact-avatar" :class="avatarTone(contact.id)">{{ initials(contact.nome) }}</span><span class="contact-details"><strong>{{ contact.nome }}</strong><small>{{ contact.email }}</small></span></div></td>
                  <td class="phone-cell">{{ contact.telefone }}</td><td class="date-cell">{{ formatDate(contact.datCri) }}</td>
                  <td><div class="row-actions">
                    <button class="icon-button" type="button" title="Editar" aria-label="Editar contato" @click="openEditModal(contact)"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M4 16.5V20h3.5L19 8.5 15.5 5 4 16.5Z"></path><path d="m13.8 6.7 3.5 3.5"></path></svg></button>
                    <button class="icon-button icon-button-danger" type="button" title="Excluir" aria-label="Excluir contato" :disabled="deletingId === contact.id" @click="removeContact(contact)"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M4.5 7h15M9 7V4.5h6V7M7 7l.8 13h8.4L17 7M10 10.5v6M14 10.5v6"></path></svg></button>
                  </div></td>
                </tr>
              </tbody>
            </table>
          </div>
          <footer v-if="!loading && totalCount > 0" class="table-footer">
            <span>Mostrando <strong>{{ contacts.length }}</strong> de <strong>{{ totalCount }}</strong> contatos</span>
            <div class="pagination">
              <button class="pagination-button" type="button" :disabled="!pageResult?.hasPreviousPage || loading" aria-label="Página anterior" @click="loadContacts(currentPage - 1)">‹</button>
              <span>Página <strong>{{ currentPage }}</strong> de <strong>{{ totalPages }}</strong></span>
              <button class="pagination-button" type="button" :disabled="!pageResult?.hasNextPage || loading" aria-label="Próxima página" @click="loadContacts(currentPage + 1)">›</button>
            </div>
          </footer>
        </div>
        <p class="api-caption"><span class="status-dot"></span>Dados consultados em tempo real na API local</p>
      </section>
    </main>

    <Transition name="toast"><div v-if="toastMessage" class="toast-message" role="status"><span class="toast-check">✓</span>{{ toastMessage }}</div></Transition>
    <Transition name="modal">
      <div v-if="modalOpen" class="modal-backdrop" @click.self="closeModal">
        <section class="contact-modal" role="dialog" aria-modal="true" aria-labelledby="modal-title">
          <header class="modal-header"><div><p class="eyebrow">{{ isEditing ? 'ATUALIZE OS DADOS' : 'NOVO REGISTRO' }}</p><h2 id="modal-title">{{ isEditing ? 'Editar contato' : 'Adicionar contato' }}</h2></div><button class="icon-button modal-close" type="button" aria-label="Fechar" @click="closeModal">×</button></header>
          <form class="contact-form" @submit.prevent="saveContact">
            <label class="field"><span>Nome completo</span><input v-model.trim="contactForm.nome" placeholder="Ex.: Ana Costa" autocomplete="name" required /></label>
            <label class="field"><span>E-mail</span><input v-model.trim="contactForm.email" type="email" placeholder="ana@empresa.com" autocomplete="email" required /></label>
            <label class="field"><span>Telefone</span><input v-model.trim="contactForm.telefone" type="tel" placeholder="(11) 91234-5678" autocomplete="tel" required /></label>
            <p v-if="formError" class="feedback feedback-error" role="alert">{{ formError }}</p>
            <footer class="modal-actions"><button class="button button-light" type="button" :disabled="savingContact" @click="closeModal">Cancelar</button><button class="button button-primary" type="submit" :disabled="savingContact">{{ savingContact ? 'Salvando...' : isEditing ? 'Salvar alterações' : 'Cadastrar contato' }}</button></footer>
          </form>
        </section>
      </div>
    </Transition>
  </div>
</template>