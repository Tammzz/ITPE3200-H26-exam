import { Fragment, useCallback, useEffect, useLayoutEffect, useRef, useState, type FormEvent, type KeyboardEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { ChatAccess, ChatMessage, ChatResponse } from '../api/types'
import { stateText } from '../auth/returnPath'
import { tabHref, type TabFailure } from '../bookings/bookingTab'
import Banner from '../shared/Banner'
import { campusValues, dayHeadingText, timeText } from '../shared/campusTime'
import Icon from '../shared/Icon'
import MessagePanel from '../shared/MessagePanel'
import Modal from '../shared/Modal'
import {
  blankMessage, deleteMessage, editMessage, getChat, maxMessageLength, messageError, sendMessage,
} from './chatService'

// Subapp 1's texts (ChatBuilder): the notes above a read-only chat, the empty chat and the toast after a deletion.
const readOnlyNotes: Partial<Record<ChatAccess, string>> = {
  ReadOnlyCheckedOut: 'You checked out, so this chat is read-only. Rejoin to send messages.',
  ReadOnlyEnded: 'This booking has ended. You can read the chat, but nobody can send messages.',
}
const emptyCanWrite = 'Start the conversation with the other members.'
const emptyReadOnly = 'Nobody has sent a message in this booking.'
const deletedToast = 'Message deleted'

// A message box grows with its text. The CSS caps it at about five lines, after which it scrolls.
function fit(box: HTMLTextAreaElement | null) {
  if (!box) return
  box.style.height = 'auto'
  box.style.height = `${box.scrollHeight + box.offsetHeight - box.clientHeight}px`
}

/* The booking page's Chat tab (Figma Join a room / chat*, Chat / *), as Subapp 1's _ChatTab: the read-only note, the
   messages under one heading per campus day, the composer and the back button.
   - Messages are React text, never HTML, so a message with tags or a script shows as typed. Line breaks are kept by
     the CSS.
   - The chat is read when the tab opens and again after each send, edit and delete, which also brings in the other
     members' new messages. As in Subapp 1 there is no timer. The answer to each write is shown straight away, so a
     failed read afterwards never hides it.
   - Your own message, while you can write, opens a menu with Edit and Delete. Edit puts the edit form in its place.
     Delete opens "Delete message?" at its own address (deletingId), so Back closes it.
   - A write refused because you checked out or the booking ended (409) reads the chat again, which then shows why it
     is read-only. Someone else's message (403) or a missing one (404) shows the page for that answer. */
export default function ChatTab({ bookingId, from, back, deletingId, onFailure }: {
  bookingId: number
  from: string | null
  back: { label: string; to: string }
  deletingId: number | null
  onFailure: (failure: TabFailure) => void
}) {
  const location = useLocation()
  const navigate = useNavigate()
  const chatHref = tabHref(bookingId, 'chat', from)

  const [chat, setChat] = useState<ChatResponse | null>(null)
  const [loadFailed, setLoadFailed] = useState(false)
  const [text, setText] = useState('')
  const [composerError, setComposerError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false) // A send, edit or delete is on its way, so a second press does nothing
  const [editing, setEditing] = useState<{ messageId: number; text: string; error: string | null } | null>(null)
  const [menuFor, setMenuFor] = useState<number | null>(null)
  const [deletedId, setDeletedId] = useState<number | null>(null) // Closes the dialog in the same render as the deletion
  const [announcement, setAnnouncement] = useState('')
  const composerRef = useRef<HTMLTextAreaElement>(null)
  const editRef = useRef<HTMLTextAreaElement>(null)
  // The element to focus once it is on screen: the message after an edit, the first menu item, the composer.
  const pendingFocus = useRef<string | null>(null)

  const load = useCallback(() => getChat(bookingId).then(loaded => {
    setChat(loaded)
    setLoadFailed(false)
  }), [bookingId])

  // A hidden booking or a non-member shows the page for it. Any other failure is the tab's designed load error.
  const loadFailedWith = useCallback((error: unknown) => {
    if (error instanceof ApiError && (error.status === 403 || error.status === 404)) onFailure({ error, mayHaveSaved: false })
    else if (!(error instanceof ApiError && error.status === 401)) setLoadFailed(true)
  }, [onFailure])

  useEffect(() => {
    load().catch(loadFailedWith)
  }, [load, loadFailedWith])

  // After Keep message or a deletion the address says where focus goes. It is applied once the messages are there.
  const focusFromState = stateText(location.state, 'focus')
  useEffect(() => {
    if (focusFromState) pendingFocus.current = focusFromState
  }, [focusFromState, location.key])
  useEffect(() => {
    const id = pendingFocus.current
    const target = id ? document.getElementById(id) : null
    if (target) {
      pendingFocus.current = null
      target.focus()
    }
  })

  useLayoutEffect(() => fit(composerRef.current), [text])
  useLayoutEffect(() => fit(editRef.current), [editing?.text])

  // The edit form takes focus when it opens, with the cursor after the text.
  const editingId = editing?.messageId
  useEffect(() => {
    const box = editRef.current
    if (editingId === undefined || !box) return
    box.focus()
    box.setSelectionRange(box.value.length, box.value.length)
  }, [editingId])

  // The open menu closes on Escape or a click outside it, and focus goes back to its message.
  useEffect(() => {
    if (menuFor === null) return
    const message = document.getElementById(`message-${menuFor}`)
    const menu = document.getElementById(`message-menu-${menuFor}`)
    function close() {
      setMenuFor(null)
      message?.focus()
    }
    const onKey = (event: globalThis.KeyboardEvent) => { if (event.key === 'Escape') close() }
    const onClick = (event: MouseEvent) => {
      const target = event.target as Node
      if (!menu?.contains(target) && !message?.contains(target)) close()
    }
    document.addEventListener('keydown', onKey)
    document.addEventListener('click', onClick)
    return () => {
      document.removeEventListener('keydown', onKey)
      document.removeEventListener('click', onClick)
    }
  }, [menuFor])

  // "Message sent." for screen readers, cleared again so the next send is announced too.
  function announce(message: string) {
    setAnnouncement('')
    window.setTimeout(() => setAnnouncement(message), 100)
    window.setTimeout(() => setAnnouncement(''), 5000)
  }

  // Reads the chat again after a write. A failure here is ignored: the write's own answer is already shown.
  const refresh = () => { load().catch(() => {}) }

  /* A refused write. Blank or too long text shows under its field. Checked out or ended reads the chat again, which
     then shows the read-only note, and focus goes to it. A failure with no answer may still have saved the change. */
  async function writeFailed(error: unknown, showFieldError: (message: string) => void) {
    if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) {
      onFailure({ error, mayHaveSaved: true })
    } else if (error.status === 400) {
      showFieldError(error.fieldErrors.content ?? blankMessage)
    } else if (error.status === 409) {
      setEditing(null)
      try {
        const loaded = await getChat(bookingId)
        if (loaded.access !== 'CanWrite') pendingFocus.current = 'chat-status'
        setChat(loaded)
      } catch (loadError) {
        loadFailedWith(loadError)
      }
    } else if (error.status !== 401) {
      onFailure({ error, mayHaveSaved: false })
    }
  }

  // Send (Figma Chat / chat-typed and chat-sent). After a send the composer is empty and keeps focus, as in Subapp 1.
  async function send(event: FormEvent) {
    event.preventDefault()
    if (busy) return
    const error = messageError(text)
    if (error) {
      setComposerError(error)
      composerRef.current?.focus()
      return
    }
    setBusy(true)
    try {
      const message = await sendMessage(bookingId, text)
      setChat(current => current && { ...current, messages: [...current.messages, message] })
      setText('')
      setComposerError(null)
      announce('Message sent.')
      composerRef.current?.focus()
      refresh()
    } catch (error) {
      await writeFailed(error, message => {
        setComposerError(message)
        composerRef.current?.focus()
      })
    } finally {
      setBusy(false)
    }
  }

  // Save on the edit form (Figma chat-edited). The same text rules as Send: an emptied message gets the blank message.
  async function saveEdit(event: FormEvent) {
    event.preventDefault()
    if (!editing || busy) return
    const error = messageError(editing.text)
    if (error) {
      setEditing({ ...editing, error })
      editRef.current?.focus()
      return
    }
    setBusy(true)
    try {
      const saved = await editMessage(bookingId, editing.messageId, editing.text)
      setChat(current => current && { ...current, messages: current.messages.map(m => m.messageId === saved.messageId ? saved : m) })
      setEditing(null)
      pendingFocus.current = `message-${saved.messageId}`
      refresh()
    } catch (error) {
      await writeFailed(error, message => {
        setEditing(current => current && { ...current, error: message })
        editRef.current?.focus()
      })
    } finally {
      setBusy(false)
    }
  }

  function cancelEdit() {
    if (!editing) return
    pendingFocus.current = `message-${editing.messageId}`
    setEditing(null)
  }

  // Your message as a menu button: a click, Enter or Space opens the menu with focus on Edit.
  function toggleMenu(messageId: number) {
    if (menuFor === messageId) {
      setMenuFor(null)
      return
    }
    pendingFocus.current = `message-menu-${messageId}-edit`
    setMenuFor(messageId)
  }

  // The arrow keys, Home and End move between Edit and Delete. Space chooses one. Tab leaves and closes the menu.
  function menuKeys(event: KeyboardEvent<HTMLDivElement>) {
    const items = [...event.currentTarget.querySelectorAll<HTMLElement>('[role="menuitem"]')]
    const index = items.indexOf(document.activeElement as HTMLElement)
    let next: HTMLElement | null = null
    if (event.key === 'ArrowDown') next = items[(index + 1) % items.length]
    else if (event.key === 'ArrowUp') next = items[(index - 1 + items.length) % items.length]
    else if (event.key === 'Home') next = items[0]
    else if (event.key === 'End') next = items[items.length - 1]
    else if (event.key === ' ') {
      event.preventDefault()
      ;(document.activeElement as HTMLElement | null)?.click()
    } else if (event.key === 'Tab') setMenuFor(null)
    if (next) {
      event.preventDefault()
      next.focus()
    }
  }

  function startEdit(message: ChatMessage) {
    setMenuFor(null)
    setEditing({ messageId: message.messageId, text: message.content, error: null })
  }

  if (loadFailed) {
    // Figma chat-load-error. Try again reads the chat again.
    return (
      <>
        <MessagePanel type="status" title="We couldn’t load messages" description="Please try again."
          actions={<button type="button" className="btn btn-primary w-full" onClick={() => load().catch(loadFailedWith)}>Try again</button>} />
        <Link className="btn btn-secondary w-full" to={back.to}>{back.label}</Link>
      </>
    )
  }
  if (!chat) return null

  const canWrite = chat.access === 'CanWrite'
  const note = readOnlyNotes[chat.access]

  // One heading per campus day, then that day's messages. They come oldest first.
  const days: { date: string; heading: string; messages: ChatMessage[] }[] = []
  for (const message of chat.messages) {
    const date = campusValues(message.sentUtc).date
    const last = days[days.length - 1]
    if (last?.date === date) last.messages.push(message)
    else days.push({ date, heading: dayHeadingText(message.sentUtc), messages: [message] })
  }

  // The line above the bubble: the sender, "(you)", the campus time and "Edited".
  const senderText = (message: ChatMessage) =>
    `${message.senderName ?? 'Deleted user'}${message.isMine ? ' (you)' : ''} · ${timeText(message.sentUtc)}${message.editedUtc ? ' · Edited' : ''}`

  return (
    <>
      {note && <div id="chat-status" tabIndex={-1}><Banner type="information" message={note} /></div>}

      {chat.messages.length === 0 ? (
        <MessagePanel type="empty" title="No messages yet" description={canWrite ? emptyCanWrite : emptyReadOnly} />
      ) : (
        <section className="chat" aria-labelledby="chat-heading">
          <h2 id="chat-heading" className="sr-only">Messages</h2>
          {days.map(day => (
            <Fragment key={day.date}>
              <h3 className="chat-day">{day.heading}</h3>
              <ol className="chat-list" role="list">
                {day.messages.map(message => editing?.messageId === message.messageId ? (
                  // Figma chat-editing and Chat / edit-blank: the message's place holds the edit form.
                  <li className="chat-message" key={message.messageId}>
                    <form className="chat-edit" onSubmit={saveEdit} noValidate>
                      <div className="field">
                        <label className="field-label" htmlFor="edit-message">Edit message</label>
                        <textarea id="edit-message" ref={editRef} rows={1} maxLength={maxMessageLength} value={editing.text}
                          className={`field-control chat-input${editing.error ? ' input-validation-error' : ''}`}
                          aria-invalid={editing.error ? true : undefined}
                          aria-describedby={editing.error ? 'edit-message-error' : undefined}
                          onChange={event => setEditing({ ...editing, text: event.target.value })}
                          onKeyDown={event => { if (event.key === 'Escape') cancelEdit() }} />
                        {editing.error && <p id="edit-message-error" className="field-error">{editing.error}</p>}
                      </div>
                      <div className="chat-edit-actions">
                        <button type="submit" className="btn btn-primary">Save</button>
                        <button type="button" className="btn btn-secondary" onClick={cancelEdit}>Cancel</button>
                      </div>
                    </form>
                  </li>
                ) : (
                  <li className={`chat-message${message.isMine ? ' chat-message-own' : ''}`} key={message.messageId}>
                    <p className="chat-sender">{senderText(message)}</p>
                    {message.canChange && canWrite ? (
                      <>
                        <button type="button" className="chat-bubble" id={`message-${message.messageId}`}
                          aria-haspopup="menu" aria-expanded={menuFor === message.messageId}
                          aria-controls={`message-menu-${message.messageId}`}
                          onClick={() => toggleMenu(message.messageId)}>
                          {message.content}
                        </button>
                        <div className={`menu chat-menu${menuFor === message.messageId ? ' is-open' : ''}`}
                          id={`message-menu-${message.messageId}`} role="menu" aria-label="Message" onKeyDown={menuKeys}>
                          <button type="button" className="menu-item" role="menuitem" id={`message-menu-${message.messageId}-edit`}
                            onClick={() => startEdit(message)}>
                            <Icon name="edit" />Edit
                          </button>
                          <Link className="menu-item" role="menuitem" onClick={() => setMenuFor(null)}
                            to={`/bookings/${bookingId}/messages/${message.messageId}/delete${from ? `?from=${from}` : ''}`}>
                            <Icon name="delete" />Delete
                          </Link>
                        </div>
                      </>
                    ) : (
                      <p className="chat-bubble" id={`message-${message.messageId}`}>{message.content}</p>
                    )}
                  </li>
                ))}
              </ol>
            </Fragment>
          ))}
        </section>
      )}

      {canWrite && (
        /* Figma Chat / Message composer: a visually hidden label, a box that grows to about five lines and then
           scrolls, and an icon-only Send. A refused message keeps its text, with the error under the row. */
        <form className="chat-composer" onSubmit={send} noValidate>
          <div className="chat-composer-row">
            <label className="sr-only" htmlFor="chat-message">Message</label>
            <textarea id="chat-message" ref={composerRef} rows={1} maxLength={maxMessageLength} placeholder="Write a message…"
              className={`field-control chat-input${composerError ? ' input-validation-error' : ''}`} value={text}
              aria-invalid={composerError ? true : undefined}
              aria-describedby={composerError ? 'chat-message-error' : undefined}
              onChange={event => setText(event.target.value)} />
            <button type="submit" className="btn btn-secondary btn-icon" aria-label="Send"><Icon name="send" /></button>
          </div>
          {composerError && <p id="chat-message-error" className="field-error">{composerError}</p>}
        </form>
      )}
      <p className="sr-only" role="status">{announcement}</p>

      <Link className="btn btn-secondary w-full" to={back.to}>{back.label}</Link>

      {deletingId !== null && deletingId !== deletedId && (
        <DeleteDialog chat={chat} messageId={deletingId} chatHref={chatHref} busy={busy}
          onKeep={() => navigate(chatHref, { state: { focus: `message-${deletingId}` } })}
          onMissing={error => onFailure({ error, mayHaveSaved: false })}
          onReadOnly={() => navigate(chatHref, { replace: true })}
          onDelete={async () => {
            if (busy) return
            setBusy(true)
            try {
              await deleteMessage(bookingId, deletingId)
              setDeletedId(deletingId)
              setChat(current => current && { ...current, messages: current.messages.filter(m => m.messageId !== deletingId) })
              navigate(chatHref, { state: { toast: deletedToast, focus: 'chat-message' } })
              refresh()
            } catch (error) {
              if (error instanceof ApiError && error.status === 409) navigate(chatHref)
              await writeFailed(error, () => {})
            } finally {
              setBusy(false)
            }
          }} />
      )}
    </>
  )
}

/* "Delete message?" (Figma Join a room / chat-delete-confirm) over the Chat tab, with the message in quotes, one line
   per line of the message. Keep message and Escape go back to the chat with focus on the message.
   As in Subapp 1, a message that isn't in this booking is Not found, someone else's is Access denied, and a chat that
   has become read-only opens without the dialog. */
function DeleteDialog({ chat, messageId, chatHref, busy, onKeep, onMissing, onReadOnly, onDelete }: {
  chat: ChatResponse
  messageId: number
  chatHref: string
  busy: boolean
  onKeep: () => void
  onMissing: (error: ApiError) => void
  onReadOnly: () => void
  onDelete: () => void
}) {
  const message = chat.messages.find(m => m.messageId === messageId)
  const canWrite = chat.access === 'CanWrite'

  useEffect(() => {
    if (!message) onMissing(new ApiError(404))
    else if (!canWrite) onReadOnly()
    else if (!message.canChange) onMissing(new ApiError(403))
  }, [message, canWrite, onMissing, onReadOnly])

  if (!message || !canWrite || !message.canChange) return null

  return (
    <Modal titleId="delete-message-title" onClose={onKeep}>
      <MessagePanel type="dialog" title="Delete message?" titleId="delete-message-title" focusTitle
        details={`“${message.content}”`.split('\n')}
        description="This removes the message for everyone in this booking."
        actions={
          <>
            <button type="button" className="btn btn-primary w-full" onClick={onDelete} aria-disabled={busy || undefined}>Delete message</button>
            <Link className="btn btn-secondary w-full" to={chatHref} state={{ focus: `message-${messageId}` }}>Keep message</Link>
          </>
        } />
    </Modal>
  )
}
