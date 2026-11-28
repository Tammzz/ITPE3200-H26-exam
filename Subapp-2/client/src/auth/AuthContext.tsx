import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError, setUnauthorizedHandler } from '../api/client'
import type { ProfileResponse, SignInResponse } from '../api/types'
import { getProfile } from '../profile/profileService'
import * as accountService from './accountService'
import { clearToken, getToken, saveToken } from './tokenStore'

/* The signed-in student for the whole app, after the course demo's AuthContext.
   The token holds no name, so the context loads the profile with it: that is the thin slice's protected call.
   - A token in localStorage that hasn't expired counts as signed in, also after a reload.
   - When the API refuses the token (401), the fetch wrapper removes it and this context forgets the student.
     ProtectedRoute then opens Sign in and keeps the page to come back to. */

interface AuthContextValue {
  isSignedIn: boolean
  student: ProfileResponse | null // null until the profile has loaded
  signIn: (response: SignInResponse) => void
  signOut: () => Promise<void>
  endSession: (notice: string) => Promise<void>
  showUnavailable: () => Promise<void>
  setStudent: (profile: ProfileResponse) => void
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined)

export function AuthProvider({ children }: { children: ReactNode }) {
  const navigate = useNavigate()
  const [token, setToken] = useState<string | null>(() => getToken())
  const [student, setStudent] = useState<ProfileResponse | null>(null)

  const forget = useCallback(() => {
    clearToken()
    setToken(null)
    setStudent(null)
  }, [])

  /* The account has no Student profile (ProfileNotFound or AccountNotFound from the API). The session can't be used,
     so this browser signs out and the Account unavailable page explains. */
  const showUnavailable = useCallback(async () => {
    await navigate('/account/unavailable', { replace: true, flushSync: true })
    forget()
  }, [navigate, forget])

  // The fetch wrapper calls this after any 401. It has already removed the token.
  useEffect(() => {
    setUnauthorizedHandler(forget)
    return () => setUnauthorizedHandler(null)
  }, [forget])

  // Load the student the token belongs to: after sign-in or registration, and after a reload with a stored token.
  useEffect(() => {
    if (!token || student) return
    getProfile()
      .then(setStudent)
      .catch((error: unknown) => {
        // ProfileNotFound: the account has no Student profile, as on Subapp 1's Account unavailable page.
        if (error instanceof ApiError && error.status === 404) showUnavailable()
        // A 401 is handled by forget() through the wrapper. Other failures leave the page to show its own error.
      })
  }, [token, student, showUnavailable])

  // After sign-in or registration: keep the token. The effect above then loads the profile with it.
  const signIn = useCallback((response: SignInResponse) => {
    saveToken(response.token, response.expiresUtc)
    setToken(response.token)
  }, [])

  /* Sign out from the menu or My profile: the API ends every session of the account, then Book a room opens,
     as in Subapp 1. The token is removed even when the API can't be reached. As in endSession, the page opens
     before the token goes, and the same applies to showUnavailable above. */
  const signOut = useCallback(async () => {
    try {
      await accountService.logout()
    } catch {
      // A 401 means the session had already ended. Anything else still signs this browser out.
    }
    await navigate('/rooms', { flushSync: true })
    forget()
  }, [navigate, forget])

  /* After a password change or account deletion: the API has ended every session. Sign in opens with the notice.
     Sign in opens first and the token goes after, so the protected page being left doesn't send the student to
     Sign in on its own, without the notice. React Router normally applies a navigation as a low-priority update,
     which would let the token change render first. flushSync makes the new page render straight away. */
  const endSession = useCallback(async (notice: string) => {
    await navigate('/login', { state: { notice }, flushSync: true })
    forget()
  }, [navigate, forget])

  const value: AuthContextValue = {
    isSignedIn: token !== null, student, signIn, signOut, endSession, showUnavailable, setStudent,
  }
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

// eslint-disable-next-line react-refresh/only-export-components -- the hook belongs with its provider
export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider.')
  return context
}
