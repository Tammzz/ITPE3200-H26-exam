/* The sign-in token, kept in localStorage as in the course demo, with the time it runs out.
   The fetch wrapper reads it for every request, and the auth context writes and clears it. */

const tokenKey = 'token'
const expiresKey = 'tokenExpiresUtc'

// The stored token, or null when there is none or it has run out. An expired token is removed straight away.
export function getToken(): string | null {
  const token = localStorage.getItem(tokenKey)
  const expires = localStorage.getItem(expiresKey)
  if (!token || !expires) return null
  if (Date.parse(expires) <= Date.now()) {
    clearToken()
    return null
  }
  return token
}

export function saveToken(token: string, expiresUtc: string) {
  localStorage.setItem(tokenKey, token)
  localStorage.setItem(expiresKey, expiresUtc)
}

export function clearToken() {
  localStorage.removeItem(tokenKey)
  localStorage.removeItem(expiresKey)
}
