import { useEffect, useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import type { ProfileOptionsResponse } from '../api/types'
import { getProfileOptions } from '../profile/profileService'
import Banner, { type BannerContent } from '../shared/Banner'
import Field, { type FieldOption } from '../shared/Field'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { accountMessages, emailError, fieldMessages, registrationBanner } from './accountMessages'
import { register } from './accountService'
import { useAuth } from './AuthContext'
import { returnPath, selectionNotice, stateText } from './returnPath'

/* Create your account (Figma Account / register, register-error, register-required, register-password-*,
   register-email-registered, register-limited and register-failed), as Subapp 1's.
   Required fields, the email format and the password length are checked here first with the API's messages.
   The API checks everything again, including the common-password list, which only the server has.
   After a refusal the entries stay, except the password. Registration signs the student in, then the page they
   asked for opens, or else the Dashboard with "Account created. You are signed in." */
export default function RegisterPage() {
  usePageTitle('Create your account')
  const { isSignedIn, signIn } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const from = returnPath(location.state)
  const [signedInOnArrival] = useState(isSignedIn)

  const [options, setOptions] = useState<ProfileOptionsResponse | null>(null)
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [programme, setProgramme] = useState('')
  const [year, setYear] = useState('')
  const [errors, setErrors] = useState<FieldErrors>({})
  const [emailRegistered, setEmailRegistered] = useState(false)
  // "Create your account to continue with …", when a guest came from Sign in to book room.
  const [banner, setBanner] = useState<BannerContent | null>(() => {
    const selection = selectionNotice(location.state, from, 'Create your account')
    return selection ? { type: 'information', message: selection } : null
  })
  const [attempt, setAttempt] = useState(0)
  const [submitting, setSubmitting] = useState(false)
  const [failure, setFailure] = useState<unknown>(null)

  useEffect(() => {
    getProfileOptions().then(setOptions).catch(setFailure)
  }, [])

  if (signedInOnArrival) return <Navigate to={from ?? '/'} replace />
  if (failure) return <ApiErrorPage error={failure} />

  const programmeOptions: FieldOption[] = [{ value: '', label: 'Select programme' }, ...(options?.programmes ?? [])]
  const yearOptions: FieldOption[] = [
    { value: '', label: 'Select year' },
    ...(options?.graduationYears ?? []).map(value => ({ value: String(value), label: String(value) })),
  ]

  function refuse(fieldErrors: FieldErrors, message: string, registered = false) {
    setErrors(fieldErrors)
    setEmailRegistered(registered)
    setBanner({ type: 'error', message })
    setAttempt(count => count + 1)
    setPassword('')
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (submitting) return

    const fieldErrors: FieldErrors = {}
    if (name.trim() === '') fieldErrors.name = fieldMessages.nameRequired
    else if (name.trim().length > 200) fieldErrors.name = fieldMessages.nameTooLong
    const emailProblem = emailError(email)
    if (emailProblem) fieldErrors.email = emailProblem
    if (password === '') fieldErrors.password = fieldMessages.passwordRequired
    else if (password.length < 15 || password.length > 128) fieldErrors.password = fieldMessages.passwordLength
    if (programme === '') fieldErrors.programme = fieldMessages.programmeRequired
    if (Object.keys(fieldErrors).length > 0) {
      refuse(fieldErrors, registrationBanner(fieldErrors, false))
      return
    }

    setSubmitting(true)
    try {
      signIn(await register({
        name: name.trim(),
        email: email.trim(),
        password,
        programme,
        graduationYear: year === '' ? null : Number(year),
      }))
      if (from) navigate(from, { replace: true })
      else navigate('/', { replace: true, state: { banner: accountMessages.registered } })
    } catch (error) {
      if (!(error instanceof ApiError)) throw error
      if (error.status === 429) refuse({}, accountMessages.tooManyAttempts)
      else if (error.result === 'InvalidFields') {
        const registered = error.body.emailRegistered === true
        refuse(error.fieldErrors, registrationBanner(error.fieldErrors, registered), registered)
      }
      // Failed: nothing was saved, so the same entries can be sent again.
      else if (error.result === 'Failed') refuse({}, accountMessages.registrationFailed)
      else setFailure(error)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Create your account</h1>
        <p className="page-lead">Create an account to book or join a study session.</p>
      </div>

      <form className="account-content" onSubmit={submit} noValidate>
        {banner && <Banner key={attempt} {...banner} />}
        <Field id="name" label="Name" autoComplete="name" value={name} onChange={setName} error={errors.name} />
        <Field id="email" label="Email" inputType="email" autoComplete="email" value={email} onChange={setEmail}
          error={errors.email} />
        {/* The email already has an account, so the student can go and sign in instead. */}
        {emailRegistered && (
          <Link className="btn-text self-start" to="/login" state={from ? { from, selection: stateText(location.state, 'selection') } : undefined}>Sign in</Link>
        )}
        <Field id="password" label="Password (15–128 characters)" kind="password" autoComplete="new-password"
          value={password} onChange={setPassword} error={errors.password} />
        <Field id="programme" label="Study programme" kind="select" options={programmeOptions} value={programme}
          onChange={setProgramme} error={errors.programme} />
        <Field id="graduationYear" label="Graduation year (optional)" kind="select" options={yearOptions} value={year}
          onChange={setYear} error={errors.graduationYear} />
        <button type="submit" className="btn btn-primary w-full">Create account</button>
        <Link className="btn-text self-start" to="/login" state={from ? { from, selection: stateText(location.state, 'selection') } : undefined}>
          Already have an account? Sign in
        </Link>
      </form>
    </div>
  )
}
