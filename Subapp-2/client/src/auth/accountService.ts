import { apiRequest } from '../api/client'
import type { LoginRequest, PasswordChangeRequest, RegisterRequest, SignInResponse } from '../api/types'

// Registering, signing in and out, and changing the password (/api/account and /api/me/password).

export const login = (request: LoginRequest) =>
  apiRequest<SignInResponse>('/api/account/login', { method: 'POST', body: request })

export const register = (request: RegisterRequest) =>
  apiRequest<SignInResponse>('/api/account/register', { method: 'POST', body: request })

// Ends the session on every device. A 401 means it had already ended, so it doesn't open Sign in.
export const logout = () =>
  apiRequest<void>('/api/account/logout', { method: 'POST', signOutOnUnauthorized: false })

export const changePassword = (request: PasswordChangeRequest) =>
  apiRequest<void>('/api/me/password', { method: 'PUT', body: request })
