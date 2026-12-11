export interface Contact {
  id: number
  nome: string
  email: string
  telefone: string
  datCri?: string | null
  datAlt?: string | null
}

export interface ContactPage {
  items: Contact[]
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export interface ContactQuery {
  pageNumber: number
  pageSize: number
  nome?: string
  email?: string
  telefone?: string
}

export interface ContactPayload {
  nome: string
  email: string
  telefone: string
}

export interface ContactUpdate extends ContactPayload {
  id: number
}

export interface Credentials {
  nome: string
  senha: string
}

export interface LoginResponse {
  id: number
  nome: string
  token: string
}