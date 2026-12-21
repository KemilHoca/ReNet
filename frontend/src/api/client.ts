import { API_URL } from '../utils/config'

/** Backend'den gelen anlaşılır hata mesajını ve HTTP durum kodunu taşır. */
export class ApiError extends Error {
  status: number

  constructor(message: string, status: number) {
    super(message)
    this.status = status
  }
}

/** Oturum süresi dolduğunda AuthProvider'a haber vermek için kullanılan olay */
export const UNAUTHORIZED_EVENT = 'internet-cafe:unauthorized'

type HttpMethod = 'GET' | 'POST' | 'PUT' | 'DELETE'

async function request<T>(method: HttpMethod, path: string, body?: unknown): Promise<T> {
  let response: Response

  try {
    response = await fetch(API_URL + path, {
      method,
      credentials: 'include', // Oturum çerezinin gönderilmesi için gerekli
      headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch {
    throw new ApiError('Sunucuya ulaşılamıyor. Backend uygulamasının çalıştığını kontrol edin.', 0)
  }

  if (!response.ok) {
    if (response.status === 401) {
      window.dispatchEvent(new Event(UNAUTHORIZED_EVENT))
    }
    throw new ApiError(await readErrorMessage(response), response.status)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return response.json()
}

async function readErrorMessage(response: Response): Promise<string> {
  try {
    const body = await response.json()
    return body.message || 'İşlem tamamlanamadı.'
  } catch {
    return 'İşlem tamamlanamadı.'
  }
}

export const api = {
  get: <T>(path: string) => request<T>('GET', path),
  post: <T>(path: string, body?: unknown) => request<T>('POST', path, body),
  put: <T>(path: string, body?: unknown) => request<T>('PUT', path, body),
  delete: (path: string) => request<void>('DELETE', path),
}

export function getErrorMessage(error: unknown): string {
  return error instanceof ApiError ? error.message : 'Beklenmeyen bir hata oluştu.'
}
