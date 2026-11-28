import { useEffect, useState } from 'react'
import { useLocation, useNavigate, useNavigationType } from 'react-router-dom'
import { stateText } from '../auth/returnPath'

/* A message passed to the next page in the navigation state, such as "Your profile changes have been saved."
   It shows once, like Subapp 1's TempData: the page keeps it, then removes it from the history entry,
   so a reload or Back doesn't show it again. The rest of the state (the page to return to) stays.
   A page that stays open between addresses (My profile and its dialog) picks up a new message, and a new
   visit without one clears the old one. The removal itself is a replace, which keeps the message. */
export function useOneOffNotice(key: string): [string | null, () => void] {
  const location = useLocation()
  const navigationType = useNavigationType()
  const navigate = useNavigate()
  const [notice, setNotice] = useState(() => stateText(location.state, key))
  const [seenKey, setSeenKey] = useState(location.key)

  if (seenKey !== location.key) {
    setSeenKey(location.key)
    const text = stateText(location.state, key)
    if (text !== null) setNotice(text)
    else if (navigationType !== 'REPLACE') setNotice(null)
  }

  useEffect(() => {
    if (stateText(location.state, key) === null) return
    const rest = { ...(location.state as Record<string, unknown>) }
    delete rest[key]
    navigate({ pathname: location.pathname, search: location.search, hash: location.hash }, { replace: true, state: rest })
  }, [key, location, navigate])

  return [notice, () => setNotice(null)]
}
