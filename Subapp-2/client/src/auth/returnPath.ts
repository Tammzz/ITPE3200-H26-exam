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
