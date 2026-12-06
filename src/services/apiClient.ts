import { getAccessToken } from '../auth/getAccessToken'

const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/+$/, '')

export class ApiError extends Error {
  readonly status: number
  readonly body: unknown

  constructor(status: number, message: string, body: unknown) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.body = body
  }
}

export interface ApiRequestOptions extends Omit<RequestInit, 'body'> {
  json?: unknown
}

async function parseBody(response: Response): Promise<unknown> {
  const text = await response.text()
  if (!text) return null
  const contentType = response.headers.get('content-type') ?? ''
  if (!contentType.includes('json')) return text
  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}

function errorMessage(response: Response, body: unknown): string {
  if (body && typeof body === 'object') {
    const { title, detail, message } = body as Record<string, unknown>
    const text = detail ?? title ?? message
    if (typeof text === 'string' && text) return text
  }
  return `Request failed with status ${response.status}${response.statusText ? ` ${response.statusText}` : ''}`
}

export async function apiRequest<T>(path: string, { json, headers, ...init }: ApiRequestOptions = {}): Promise<T> {
  const requestHeaders = new Headers(headers)
  requestHeaders.set('Accept', 'application/json')
  if (json !== undefined) requestHeaders.set('Content-Type', 'application/json')

  const token = await getAccessToken()
  if (token) requestHeaders.set('Authorization', `Bearer ${token}`)

  const url = `${API_BASE_URL}${path.startsWith('/') ? path : `/${path}`}`
  const response = await fetch(url, {
    ...init,
    headers: requestHeaders,
    body: json === undefined ? undefined : JSON.stringify(json),
  })

  const body = await parseBody(response)
  if (!response.ok) throw new ApiError(response.status, errorMessage(response, body), body)
  return body as T
}

export const apiClient = {
  get: <T>(path: string, options?: Omit<ApiRequestOptions, 'method' | 'json'>) =>
    apiRequest<T>(path, { ...options, method: 'GET' }),
  post: <T>(path: string, json?: unknown, options?: Omit<ApiRequestOptions, 'method' | 'json'>) =>
    apiRequest<T>(path, { ...options, method: 'POST', json }),
  put: <T>(path: string, json?: unknown, options?: Omit<ApiRequestOptions, 'method' | 'json'>) =>
    apiRequest<T>(path, { ...options, method: 'PUT', json }),
  delete: <T>(path: string, options?: Omit<ApiRequestOptions, 'method' | 'json'>) =>
    apiRequest<T>(path, { ...options, method: 'DELETE' }),
}
