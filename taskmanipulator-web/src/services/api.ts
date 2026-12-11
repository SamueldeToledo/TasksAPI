import type {
  ContactPage,
  ContactPayload,
  ContactQuery,
  ContactUpdate,
  Credentials,
  LoginResponse,
} from '../types/contact'

const TOKEN_KEY = 'taskmanipulator.token'
const USER_KEY = 'taskmanipulator.user'

export class ApiError extends Error {
  readonly status: number

  constructor(message: string, status: number) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

function getMessage(payload: unknown, status: number): string {
  if (typeof payload === 'string' && payload.trim()) return payload

  if (payload && typeof payload === 'object') {
    const body = payload as { message?: string; title?: string; detail?: string }
    if (body.message) return body.message
    if (body.detail) return body.detail
    if (body.title) return body.title
  }

  return 'A API não conseguiu concluir a solicitação (HTTP ' + status + ').'
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers)
  const token = getToken()

  if (options.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }
  if (token) headers.set('Authorization', 'Bearer ' + token)

  const response = await fetch('/api' + path, { ...options, headers })
  const text = await response.text()
  let payload: unknown

  if (text) {
    try {
      payload = JSON.parse(text)
    } catch {
      payload = text
    }
  }

  if (!response.ok) {
    throw new ApiError(getMessage(payload, response.status), response.status)
  }

  return payload as T
}

function jsonBody(value: unknown): string {
  return JSON.stringify(value)
}

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function getStoredUser(): string {
  return localStorage.getItem(USER_KEY) ?? ''
}

export function saveSession(token: string, user: string): void {
  localStorage.setItem(TOKEN_KEY, token)
  localStorage.setItem(USER_KEY, user)
}

export function clearSession(): void {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USER_KEY)
}

export function login(credentials: Credentials): Promise<LoginResponse> {
  return request<LoginResponse>('/Authentication/login', {
    method: 'POST',
    body: jsonBody(credentials),
  })
}

export function register(credentials: Credentials): Promise<void> {
  return request<void>('/Authentication/register', {
    method: 'POST',
    body: jsonBody(credentials),
  })
}

export function listContacts(query: ContactQuery): Promise<ContactPage> {
  const params = new URLSearchParams({
    pageNumber: String(query.pageNumber),
    pageSize: String(query.pageSize),
  })

  if (query.nome) params.set('nome', query.nome)
  if (query.email) params.set('email', query.email)
  if (query.telefone) params.set('telefone', query.telefone)

  return request<ContactPage>('/Contatos?' + params.toString())
}

export function createContact(contact: ContactPayload): Promise<unknown> {
  return request('/Contatos', {
    method: 'POST',
    body: jsonBody(contact),
  })
}

export function updateContact(contact: ContactUpdate): Promise<unknown> {
  return request('/Contatos', {
    method: 'PUT',
    body: jsonBody(contact),
  })
}

export function deleteContact(id: number): Promise<unknown> {
  return request('/Contatos', {
    method: 'DELETE',
    body: jsonBody({ id }),
  })
}