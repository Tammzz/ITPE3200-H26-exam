import { apiRequest } from '../api/client'
import type { ChatMessage, ChatResponse } from '../api/types'

// The booking page's Chat tab (/api/bookings/{id}/messages). Every call needs a token.

// The chat as this student may see it: whether they can write, and the messages oldest first.
export const getChat = (bookingId: number) => apiRequest<ChatResponse>(`/api/bookings/${bookingId}/messages`)

// Send. The answer is the saved message, as the list shows it.
export const sendMessage = (bookingId: number, content: string) =>
  apiRequest<ChatMessage>(`/api/bookings/${bookingId}/messages`, { method: 'POST', body: { content } })

// Save an edit of the student's own message. The answer is the edited message.
export const editMessage = (bookingId: number, messageId: number, content: string) =>
  apiRequest<ChatMessage>(`/api/bookings/${bookingId}/messages/${messageId}`, { method: 'PUT', body: { content } })

// Delete the student's own message for everyone.
export const deleteMessage = (bookingId: number, messageId: number) =>
  apiRequest<void>(`/api/bookings/${bookingId}/messages/${messageId}`, { method: 'DELETE' })

/* Subapp 1's text rules (MessageValidator), so the composer shows the message before anything is sent. The API
   checks again with the same texts. The text is trimmed, a line break counts as one character, and 500 is the most. */
export const maxMessageLength = 500
export const blankMessage = 'Write a message before sending.'
export const tooLongMessage = 'Use 500 characters or fewer.'

export function messageError(text: string): string | null {
  const trimmed = text.replace(/\r\n/g, '\n').trim()
  if (trimmed.length === 0) return blankMessage
  return trimmed.length > maxMessageLength ? tooLongMessage : null
}
