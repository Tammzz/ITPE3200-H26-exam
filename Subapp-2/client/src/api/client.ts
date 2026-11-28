import { clearToken, getToken } from '../auth/tokenStore'

/* The one fetch wrapper every service file uses. It adds the API address from VITE_API_URL and the token,
   sends and reads JSON, and turns every answer that isn't a success into an ApiError:
   - 401: the token has expired or was rejected. The token is removed and the auth context is told, so it can
     open Sign in and come back to the current page afterwards.
   - ProblemDetails: the API's "result" name and its field errors, one message per field, keyed by the field's
     JSON name ("email", "invitees[1]"), ready to show under each field.
   - 429: the seconds from Retry-After, for "Too many attempts". */

const apiUrl = import.meta.env.VITE_API_URL

// Field name → the message shown under that field. The API can send several, and the forms show the first.
export type FieldErrors = Record<string, string>

export class ApiError extends Error {
  readonly status: number // 0 when the API couldn't be reached
  readonly result: string | null // The service result, such as "LockedOut", when the API sent one
  readonly fieldErrors: FieldErrors
  readonly body: Record<string, unknown> // The whole ProblemDetails, for extra fields such as emailRegistered
  readonly retryAfter: number | null

  constructor(status: number, body: Record<string, unknown> = {}, retryAfter: number | null = null) {
    super(`API request failed with status ${status}`)
    this.status = status
    this.body = body
    this.result = typeof body.result === 'string' ? body.result : null
    this.fieldErrors = firstMessages(body.errors)
    this.retryAfter = retryAfter
  }
}

// Set by the auth context. Called once per rejected request, after the token has been removed.
let unauthorizedHandler: (() => void) | null = null

export function setUnauthorizedHandler(handler: (() => void) | null) {
  unauthorizedHandler = handler
}

interface RequestOptions {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  body?: unknown
  /* Sign-out turns this off: its 401 only means the session had already ended, and it opens Book a room
     instead of Sign in. */
  signOutOnUnauthorized?: boolean
  signal?: AbortSignal // Cancels a request that is no longer needed, such as an older student search
}

// Sends one request and returns the response body, or undefined for 204 No Content.
export async function apiRequest<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { method = 'GET', body, signOutOnUnauthorized = true, signal } = options

  const headers: Record<string, string> = {}
  const token = getToken()
  if (token) headers.Authorization = `Bearer ${token}`
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  let response: Response
  try {
    response = await fetch(`${apiUrl}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal,
    })
  } catch (error) {
    // A cancelled request is passed on as it is, so the caller can ignore it.
    if (signal?.aborted) throw error
    // The API is down, or the browser refused the request (CORS). The pages show Something went wrong.
    throw new ApiError(0)
  }

  if (response.status === 401) {
    clearToken()
    if (signOutOnUnauthorized) unauthorizedHandler?.()
    throw new ApiError(401)
  }

  if (response.ok) {
    if (response.status === 204) return undefined as T
    return (await response.json()) as T
  }

  // Some refusals (429, a 404 for an unknown address) come without a body.
  const problem = await response.json().catch(() => ({}))
  const retryAfter = Number(response.headers.get('Retry-After')) || null
  throw new ApiError(response.status, problem, retryAfter)
}

function firstMessages(errors: unknown): FieldErrors {
  const result: FieldErrors = {}
  if (errors && typeof errors === 'object') {
    for (const [field, messages] of Object.entries(errors)) {
      if (Array.isArray(messages) && typeof messages[0] === 'string') result[field] = messages[0]
    }
  }
  return result
}
