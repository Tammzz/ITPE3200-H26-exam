// The booking page's tabs in its address, shared by the tab row and the pages that link to a tab.

export type BookingTab = 'overview' | 'members' | 'chat'

// The tab in the address: ?tab=members or ?tab=chat, the Overview otherwise.
export function readTab(value: string | null): BookingTab {
  return value === 'members' || value === 'chat' ? value : 'overview'
}

// The booking page on one tab, keeping where it was opened from (from=dashboard or from=activities).
export function tabHref(bookingId: number, tab: BookingTab, from: string | null): string {
  const params = new URLSearchParams()
  if (tab !== 'overview') params.set('tab', tab)
  if (from) params.set('from', from)
  const query = params.toString()
  return `/bookings/details/${bookingId}${query ? `?${query}` : ''}`
}

// A tab that couldn't load or save shows the page for that answer in place of the booking page.
export interface TabFailure {
  error: unknown
  mayHaveSaved: boolean // After a failed write the change may still have been saved (Something went wrong says so)
}
