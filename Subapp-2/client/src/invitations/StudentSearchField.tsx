import { useEffect, useRef, useState, type KeyboardEvent, type Ref } from 'react'
import { ApiError } from '../api/client'
import type { SuggestedStudent } from '../api/types'
import Icon from '../shared/Icon'
import { suggestStudents } from './invitationService'

/* After a refused search (429) no student search is sent until Retry-After has passed. The limit counts per account,
   so the pause holds for every field on every page. */
let pausedUntil = 0

/* The student email field under Invite students (Figma Book / invite-search and Join a room / organiser-members), with
   the suggestion menu as Subapp 1's site.js has it: a combobox with a listbox.
   - After 300 ms without typing, and from 3 characters, it asks for up to 5 students whose email starts with the text
     and shows them under the field. A text that found nobody isn't searched again while it only gets longer.
   - The arrow keys move through the students, Enter chooses one and Escape closes the menu. Focus stays in the field,
     and the highlighted student is named with aria-activedescendant.
   - Choosing a student only fills in the email: Add and Invite still check it. A failed or refused search keeps the
     menu closed, and the field still takes a full email.
   onEnter is what Enter does when no student is highlighted. Without it, Enter submits the field's form. */
export default function StudentSearchField({ id, value, onChange, error, hintId, scope, onEnter, inputRef }: {
  id: string
  value: string
  onChange: (value: string) => void
  error?: string | null
  hintId: string
  scope: { bookingId?: number; added?: string[] }
  onEnter?: () => void
  inputRef?: Ref<HTMLInputElement>
}) {
  const [students, setStudents] = useState<SuggestedStudent[]>([])
  const [typed, setTyped] = useState('') // The text the shown students answer, for the bold start of each email
  const [active, setActive] = useState(-1)
  const timer = useRef(0)
  const request = useRef<AbortController | null>(null)
  const foundNobody = useRef<string | null>(null)
  const latestScope = useRef(scope)
  const listId = `${id}-suggestions`
  const errorId = `${id}-error`
  const open = students.length > 0

  useEffect(() => {
    latestScope.current = scope
  })

  // A search still waiting or on its way is dropped when the field goes.
  useEffect(() => () => {
    window.clearTimeout(timer.current)
    request.current?.abort()
  }, [])

  // The highlighted student stays in view in a list that scrolls.
  useEffect(() => {
    if (active >= 0) document.getElementById(`${listId}-${active}`)?.scrollIntoView({ block: 'nearest' })
  }, [active, listId])

  function close() {
    window.clearTimeout(timer.current)
    request.current?.abort()
    setStudents([])
    setActive(-1)
  }

  async function search(text: string) {
    const lower = text.toLowerCase()
    if (text.length < 3 || (foundNobody.current && lower.startsWith(foundNobody.current)) || Date.now() < pausedUntil) {
      close()
      return
    }
    request.current?.abort()
    const controller = new AbortController()
    request.current = controller
    try {
      const response = await suggestStudents(text, latestScope.current, controller.signal)
      foundNobody.current = response.students.length === 0 ? lower : null
      setStudents(response.students)
      setTyped(text)
      setActive(-1)
    } catch (failure) {
      if (controller.signal.aborted) return
      if (failure instanceof ApiError && failure.status === 429) pausedUntil = Date.now() + (failure.retryAfter ?? 60) * 1000
      setStudents([])
      setActive(-1)
    }
  }

  function type(next: string) {
    onChange(next)
    window.clearTimeout(timer.current)
    timer.current = window.setTimeout(() => search(next.trim()), 300)
  }

  function choose(student: SuggestedStudent) {
    onChange(student.email)
    close()
  }

  function keyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.nativeEvent.isComposing) return
    if (open && event.key === 'ArrowDown') {
      event.preventDefault()
      setActive((active + 1) % students.length)
    } else if (open && event.key === 'ArrowUp') {
      event.preventDefault()
      setActive(active <= 0 ? students.length - 1 : active - 1)
    } else if (open && event.key === 'Enter' && active >= 0) {
      event.preventDefault()
      choose(students[active])
    } else if (open && event.key === 'Escape') {
      event.preventDefault()
      close()
    } else if (event.key === 'Enter' && onEnter) {
      event.preventDefault()
      close()
      onEnter()
    }
  }

  return (
    <div className="field">
      <label className="sr-only" htmlFor={id}>Student email</label>
      <div className="field-has-icon">
        <span className="field-icon"><Icon name="search" /></span>
        <input id={id} name={id} ref={inputRef} type="email" autoComplete="off" placeholder="Find student by email"
          className={`field-control${error ? ' input-validation-error' : ''}`} value={value}
          onChange={event => type(event.target.value)} onKeyDown={keyDown} onBlur={close}
          aria-describedby={`${hintId} ${errorId}`} aria-invalid={error ? true : undefined}
          role="combobox" aria-autocomplete="list" aria-controls={listId} aria-expanded={open}
          aria-activedescendant={active >= 0 ? `${listId}-${active}` : undefined} />
        {/* Pressing a student keeps focus in the field, so it doesn't lose focus and close the menu first. */}
        <ul id={listId} className="menu student-menu" role="listbox" aria-label="Students" hidden={!open}
          onMouseDown={event => event.preventDefault()}>
          {students.map((student, i) => {
            const matched = student.email.toLowerCase().startsWith(typed.toLowerCase()) ? typed.length : 0
            return (
              <li key={student.email} id={`${listId}-${i}`} className="student-option" role="option"
                aria-selected={i === active} onClick={() => choose(student)}>
                <span>{student.name}</span>
                <span className="student-option-email"><strong>{student.email.slice(0, matched)}</strong>{student.email.slice(matched)}</span>
              </li>
            )
          })}
        </ul>
      </div>
      <span className={`field-error ${error ? 'field-validation-error' : 'field-validation-valid'}`} id={errorId}>{error}</span>
    </div>
  )
}
