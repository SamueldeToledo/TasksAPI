<script setup lang="ts">
import Paginator from 'primevue/paginator'

export interface ContactPageChange {
  page: number
  pageSize: number
}

const props = defineProps<{
  currentPage: number
  pageSize: number
  totalCount: number
}>()

const emit = defineEmits<{ change: [value: ContactPageChange] }>()

function onPage(event: { page: number; rows: number }): void {
  emit('change', {
    page: event.page + 1,
    pageSize: event.rows,
  })
}
</script>

<template>
  <footer class="table-footer">
    <span>Exibindo página <strong>{{ currentPage }}</strong> de <strong>{{ Math.max(1, Math.ceil(totalCount / pageSize)) }}</strong> · <strong>{{ totalCount }}</strong> contatos</span>
    <Paginator
      :first="(currentPage - 1) * pageSize"
      :rows="pageSize"
      :total-records="totalCount"
      :rows-per-page-options="[10, 20, 50]"
      template="FirstPageLink PrevPageLink CurrentPageReport NextPageLink LastPageLink RowsPerPageDropdown"
      current-page-report-template="{first}–{last} de {totalRecords}"
      class="contacts-paginator"
      @page="onPage"
    />
  </footer>
</template>
