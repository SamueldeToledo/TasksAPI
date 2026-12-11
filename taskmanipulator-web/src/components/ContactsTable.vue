<script setup lang="ts">
import Button from 'primevue/button'
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import type { Contact } from '../types/contact'

defineProps<{
  contacts: Contact[]
  loading: boolean
  hasFilters: boolean
}>()

const emit = defineEmits<{
  create: []
  clearFilters: []
  edit: [contact: Contact]
  remove: [contact: Contact]
}>()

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
</script>

<template>
  <div class="table-card">
    <div class="table-scroll">
      <DataTable
        :value="contacts"
        :loading="loading"
        data-key="id"
        row-hover
        :table-style="{ minWidth: '46rem' }"
        class="contacts-data-table"
      >
        <Column header="CONTATO" style="min-width: 18rem">
          <template #body="{ data }">
            <div class="contact-cell">
              <span class="contact-avatar" :class="avatarTone(data.id)">{{ initials(data.nome) }}</span>
              <span class="contact-details">
                <strong>{{ data.nome }}</strong>
                <small>{{ data.email }}</small>
              </span>
            </div>
          </template>
        </Column>
        <Column field="telefone" header="TELEFONE" />
        <Column header="CADASTRADO EM">
          <template #body="{ data }">{{ formatDate(data.datCri) }}</template>
        </Column>
        <Column header="AÇÕES" style="width: 8rem">
          <template #body="{ data }">
            <div class="row-actions">
              <Button
                type="button"
                text
                class="icon-button"
                title="Editar"
                aria-label="Editar contato"
                @click="emit('edit', data)"
              >✎</Button>
              <Button
                type="button"
                text
                severity="danger"
                class="icon-button icon-button-danger"
                title="Excluir"
                aria-label="Excluir contato"
                @click="emit('remove', data)"
              >×</Button>
            </div>
          </template>
        </Column>

        <template #empty>
          <div class="empty-state">
            <span class="empty-icon" aria-hidden="true">◎</span>
            <strong>{{ hasFilters ? 'Nenhum resultado encontrado' : 'Sua lista começa aqui' }}</strong>
            <p>{{ hasFilters ? 'Tente outro nome, e-mail ou telefone.' : 'Cadastre seu primeiro contato.' }}</p>
            <Button
              v-if="hasFilters"
              label="Limpar filtros"
              text
              severity="secondary"
              @click="emit('clearFilters')"
            />
            <Button v-else label="Cadastrar contato" class="button button-primary" @click="emit('create')" />
          </div>
        </template>
      </DataTable>
    </div>
  </div>
</template>
