<script setup lang="ts">
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'

export interface ContactFilterValues {
  nome: string
  email: string
  telefone: string
}

const props = defineProps<{ modelValue: ContactFilterValues }>()
const emit = defineEmits<{
  'update:modelValue': [value: ContactFilterValues]
  search: []
  clear: []
}>()

function updateField(field: keyof ContactFilterValues, value: unknown): void {
  emit('update:modelValue', {
    ...props.modelValue,
    [field]: String(value ?? ''),
  })
}
</script>

<template>
  <section class="filter-card">
    <div class="filter-heading">
      <div>
        <h2>Encontre alguém</h2>
        <p>Filtre sua lista por nome, e-mail ou telefone.</p>
      </div>
      <Button label="Limpar filtros" text severity="secondary" class="text-button clear-button" @click="emit('clear')" />
    </div>

    <form class="filter-form" @submit.prevent="emit('search')">
      <label class="filter-field">
        <span>Nome</span>
        <InputText
          :model-value="modelValue.nome"
          placeholder="Ex.: Ana Costa"
          @update:model-value="updateField('nome', $event)"
        />
      </label>
      <label class="filter-field">
        <span>E-mail</span>
        <InputText
          :model-value="modelValue.email"
          inputmode="email"
          placeholder="nome@empresa.com"
          @update:model-value="updateField('email', $event)"
        />
      </label>
      <label class="filter-field">
        <span>Telefone</span>
        <InputText
          :model-value="modelValue.telefone"
          type="tel"
          placeholder="(11) 91234-5678"
          @update:model-value="updateField('telefone', $event)"
        />
      </label>
      <Button type="submit" label="Buscar" class="button button-dark search-button" />
    </form>
  </section>
</template>
