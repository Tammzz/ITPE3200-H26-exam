import { createContext, useContext, useState, type ReactNode } from 'react'
import { useAuth } from '../auth/AuthContext'
import type { BookingDraft } from './draft'

/* The booking form between its steps, in place of Subapp 1's protected draft. It lives in memory only, so typed
   text never reaches storage. A reload loses it, and the pages then say the draft is unavailable, as Subapp 1 does
   for an expired draft.
   - Add booking details keeps it when the student moves on to Check your booking, Change room or the room page.
   - Edit booking keeps it for Change room, with the booking's id (draftFor tells the two apart).
   - A refused Confirm booking puts the API's messages in it, and Add booking details shows them.
   Signing out clears it, because another student may sign in on this browser next. */

interface DraftContextValue {
  draft: BookingDraft | null
  setDraft: (draft: BookingDraft | null) => void
}

const DraftContext = createContext<DraftContextValue | undefined>(undefined)

export function BookingDraftProvider({ children }: { children: ReactNode }) {
  const { isSignedIn } = useAuth()
  const [draft, setDraft] = useState<BookingDraft | null>(null)

  // Cleared while rendering, as soon as the student is signed out, so no page shows it in between.
  const [signedIn, setSignedIn] = useState(isSignedIn)
  if (signedIn !== isSignedIn) {
    setSignedIn(isSignedIn)
    if (!isSignedIn) setDraft(null)
  }

  return <DraftContext.Provider value={{ draft, setDraft }}>{children}</DraftContext.Provider>
}

// eslint-disable-next-line react-refresh/only-export-components -- the hook belongs with its provider
export function useBookingDraft(): DraftContextValue {
  const context = useContext(DraftContext)
  if (!context) throw new Error('useBookingDraft must be used inside BookingDraftProvider.')
  return context
}
