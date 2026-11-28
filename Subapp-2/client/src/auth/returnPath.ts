import type { Path } from 'react-router-dom'

/* The page a student asked for before signing in, which ProtectedRoute puts in the navigation state.
   Only a path on this site is accepted ("/profile", never "//other.site"), so sign-in can't send anyone away. */
export function returnPath(state: unknown): Partial<Path> | null {
  const from = (state as { from?: Partial<Path> } | null)?.from
  const pathname = from?.pathname
  if (typeof pathname !== 'string' || !pathname.startsWith('/') || pathname.startsWith('//')) return null
  return { pathname, search: from?.search ?? '', hash: from?.hash ?? '' }
}

// A one-off message in the navigation state, such as "Password changed. Sign in again."
export function stateText(state: unknown, key: string): string | null {
  const value = (state as Record<string, unknown> | null)?.[key]
  return typeof value === 'string' ? value : null
}

/* "Sign in to continue with A-204, Thu, 1 Oct 2026 14:00–16:00. Nothing is reserved yet." on Sign in and
   "Create your account to continue with …" on registration, as in Subapp 1. Only while the page to return to is
   Add booking details, which is where Sign in to book room sends a guest. The form checks the values again. */
export function selectionNotice(state: unknown, from: Partial<Path> | null, action: string): string | null {
  const selection = stateText(state, 'selection')
  if (!selection || from?.pathname !== '/bookings/create') return null
  return `${action} to continue with ${selection}. Nothing is reserved yet.`
}
