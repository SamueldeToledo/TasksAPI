<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import type { Contact, ContactPayload, ContactUpdate } from '../types/contact'

const props = defineProps<{
  visible: boolean
  contact: Contact | null
  saving: boolean
  serverError: string
}>()

const emit = defineEmits<{
  close: []
  save: [payload: ContactPayload | ContactUpdate]
}>()

const form = reactive({
  id: null as number | null,
  nome: '',
  email: '',
  telefone: '',
})
const validationError = ref('')
const isEditing = computed(() => form.id !== null)
const dialogVisible = computed({
  get: () => props.visible,
  set: (value: boolean) => {
    if (!value && !props.saving) emit('close')
  },
})

watch(
  () => [props.visible, props.contact] as const,
  ([visible, contact]) => {
    if (!visible) return
    form.id = contact?.id ?? null
    form.nome = contact?.nome ?? ''
    form.email = contact?.email ?? ''
    form.telefone = contact?.telefone ?? ''
    validationError.value = ''
  },
  { immediate: true },
)

function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
}

function isValidBrazilianPhone(phone: string): boolean {
  return /^(?:\+?55\s?)?\(?[1-9]\d\)?\s?(?:9\d{4}|[2-5]\d{3})-?\d{4}$/.test(phone)
}

function submit(): void {
  const nome = form.nome.trim()
  const email = form.email.trim()
  const telefone = form.telefone.trim()

  if (!nome || !email || !telefone) {
    validationError.value = 'Preencha nome, e-mail e telefone.'
    return
  }
  if (!isValidEmail(email)) {
    validationError.value = 'Digite um e-mail válido.'
    return
  }
  if (!isValidBrazilianPhone(telefone)) {
    validationError.value = 'Use um telefone brasileiro válido, por exemplo (11) 91234-5678.'
    return
  }

  validationError.value = ''
  if (form.id === null) {
    emit('save', { nome, email, telefone })
  } else {
    emit('save', { id: form.id, nome, email, telefone })
  }
}
</script>

<template>
  <Dialog
    v-model:visible="dialogVisible"
    modal
    :draggable="false"
    :header="isEditing ? 'Editar contato' : 'Adicionar contato'"
    :style="{ width: 'min(94vw, 465px)' }"
    class="contact-dialog"
  >
    <form class="contact-form" @submit.prevent="submit">
      <label class="field">
        <span>Nome completo</span>
        <InputText v-model.trim="form.nome" placeholder="Ex.: Ana Costa" autocomplete="name" />
      </label>
      <label class="field">
        <span>E-mail</span>
        <InputText v-model.trim="form.email" type="email" placeholder="ana@empresa.com" autocomplete="email" />
      </label>
      <label class="field">
        <span>Telefone</span>
        <InputText v-model.trim="form.telefone" type="tel" placeholder="(11) 91234-5678" autocomplete="tel" />
      </label>

      <p v-if="validationError" class="feedback feedback-error" role="alert">{{ validationError }}</p>
      <p v-else-if="serverError" class="feedback feedback-error" role="alert">{{ serverError }}</p>

      <footer class="modal-actions">
        <Button
          type="button"
          label="Cancelar"
          severity="secondary"
          :disabled="saving"
          @click="dialogVisible = false"
        />
        <Button
          type="submit"
          :label="saving ? 'Salvando...' : isEditing ? 'Salvar alterações' : 'Cadastrar contato'"
          :loading="saving"
          class="button button-primary"
        />
      </footer>
    </form>
  </Dialog>
</template>
