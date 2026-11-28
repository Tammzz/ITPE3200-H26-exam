import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import Banner, { type BannerContent } from '../shared/Banner'
import Field from '../shared/Field'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import { accountMessages, emailError, fieldMessages, signInFieldsBanner } from './accountMessages'
import { login } from './accountService'
import { useAuth } from './AuthContext'
import { returnPath, selectionNotice, stateText } from './returnPath'

/* Sign in (Figma Account / signin, signin-error, signin-locked, signin-limited, signin-invalid, signin-required and
   password-saved), as Subapp 1's. After signing in, the page the student asked for opens, or else the Dashboard.
   Empty fields and an invalid email are checked here first with the API's messages, and the API checks them again.
   After a refusal the email stays and the password is cleared, as a password is never shown again. */
export default function LoginPage() {
  usePageTitle('Sign in')
  const { isSignedIn, signIn } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const from = returnPath(location.state)

  // "Password changed. Sign in again." or "Your account was deleted."
  const [notice] = useOneOffNotice('notice')
  /* A student who is already signed in has nothing to do here. Checked on arrival only, not after signing in.
     A notice means this browser is being signed out after a password change or deletion, so the page stays. */
  const [signedInOnArrival] = useState(isSignedIn && !notice)

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [errors, setErrors] = useState<FieldErrors>({})
  /* "Sign in to continue with A-204, Thu, 1 Oct 2026 14:00–16:00. Nothing is reserved yet." A guest's Sign in to
     book room comes here with the booking form as the page to return to, and the selection it names. */
  const selection = selectionNotice(location.state, from, 'Sign in')
  const [banner, setBanner] = useState<BannerContent | null>(
    notice ? { type: 'information', message: notice } : selection ? { type: 'information', message: selection } : null)
  const [submitting, setSubmitting] = useState(false)
  // Each refusal shows the banner afresh, so screen readers announce it again even when the text is the same.
  const [attempt, setAttempt] = useState(0)
  const [failure, setFailure] = useState<unknown>(null)

  if (signedInOnArrival) return <Navigate to={from ?? '/'} replace />
  if (failure) return <ApiErrorPage error={failure} />

  function refuse(fieldErrors: FieldErrors, message: string) {
    setErrors(fieldErrors)
    setBanner({ type: 'error', message })
    setAttempt(count => count + 1)
    setPassword('')
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    // A second press while the first is on its way does nothing. The button isn't disabled, so it keeps focus.
    if (submitting) return

    // Format problems first. They say nothing about which accounts exist and don't count towards the lockout.
    const fieldErrors: FieldErrors = {}
    const emailProblem = emailError(email)
    if (emailProblem) fieldErrors.email = emailProblem
    if (password === '') fieldErrors.password = fieldMessages.signInPasswordRequired
    if (Object.keys(fieldErrors).length > 0) {
      refuse(fieldErrors, signInFieldsBanner(fieldErrors))
      return
    }

    setSubmitting(true)
    try {
      signIn(await login({ email: email.trim(), password }))
      navigate(from ?? '/', { replace: true })
    } catch (error) {
      if (!(error instanceof ApiError)) throw error
      if (error.result === 'AccountUnavailable') navigate('/account/unavailable', { replace: true })
      else if (error.status === 429) refuse({}, accountMessages.tooManyAttempts)
      else if (error.result === 'LockedOut') refuse({}, accountMessages.signInLocked)
      else if (error.result === 'Failed') refuse({}, accountMessages.signInFailed)
      else if (error.result === 'InvalidFields') refuse(error.fieldErrors, signInFieldsBanner(error.fieldErrors))
      else setFailure(error)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Sign in</h1>
        <p className="page-lead">Book a room or join a study session.</p>
      </div>

      {/* noValidate: the page checks the fields itself, with the messages the design uses. */}
      <form className="account-content" onSubmit={submit} noValidate>
        {banner && <Banner key={attempt} {...banner} />}
        <Field id="email" label="Email" inputType="email" autoComplete="username" value={email} onChange={setEmail}
          error={errors.email} />
        <Field id="password" label="Password" kind="password" autoComplete="current-password" value={password}
          onChange={setPassword} error={errors.password} />
        <button type="submit" className="btn btn-primary w-full">Sign in</button>
        <Link className="btn-text self-start" to="/register" state={from ? { from, selection: stateText(location.state, 'selection') } : undefined}>
          Create an account
        </Link>
      </form>
    </div>
  )
}
