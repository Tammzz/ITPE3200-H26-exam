import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import type { ProfileOptionsResponse } from '../api/types'
import { accountMessages, fieldMessages } from '../auth/accountMessages'
import { useAuth } from '../auth/AuthContext'
import Banner from '../shared/Banner'
import Field, { type FieldOption } from '../shared/Field'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { getProfile, getProfileOptions, updateProfile } from './profileService'

/* Edit profile (Figma Account / edit, edit-no-year, edit-cleared, profile-error and edit-name-long), as Subapp 1's:
   name, programme and year. The email belongs to the account and is shown read only.
   Clear year sets the year to Not provided on the form. Nothing is saved until Save changes, and Cancel leaves
   the profile as it was. After saving, My profile opens with "Your profile changes have been saved." */
export default function EditProfilePage() {
  usePageTitle('Edit profile')
  const { setStudent, showUnavailable } = useAuth()
  const navigate = useNavigate()

  const [options, setOptions] = useState<ProfileOptionsResponse | null>(null)
  const [email, setEmail] = useState('')
  const [name, setName] = useState('')
  const [programme, setProgramme] = useState('')
  const [year, setYear] = useState('')
  const [errors, setErrors] = useState<FieldErrors>({})
  const [refused, setRefused] = useState(0) // Each refusal shows the banner afresh, so it is announced again
  const [submitting, setSubmitting] = useState(false)
  const [failure, setFailure] = useState<{ error: unknown; changeMayHaveSaved: boolean } | null>(null)

  useEffect(() => {
    Promise.all([getProfile(), getProfileOptions()])
      .then(([profile, loadedOptions]) => {
        setEmail(profile.email)
        setName(profile.name)
        setProgramme(profile.programme)
        setYear(profile.graduationYear?.toString() ?? '')
        setOptions(loadedOptions)
      })
      .catch((error: unknown) => {
        if (error instanceof ApiError && error.result === 'ProfileNotFound') showUnavailable()
        else setFailure({ error, changeMayHaveSaved: false })
      })
  }, [showUnavailable])

  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.changeMayHaveSaved} />
  // The heading shows straight away, so focus can move to it while the page loads its data.
  const heading = (
    <div className="page-heading">
      <h1>Edit profile</h1>
      <p className="page-lead">Update your name and study details.</p>
    </div>
  )
  if (!options) return <div className="page-content account-page">{heading}</div>

  const yearOptions: FieldOption[] = [
    { value: '', label: 'Not provided' },
    ...options.graduationYears.map(value => ({ value: String(value), label: String(value) })),
  ]

  function refuse(fieldErrors: FieldErrors) {
    setErrors(fieldErrors)
    setRefused(count => count + 1)
  }

  // The Clear year button disappears once the year is cleared, so focus moves to the year field it changed.
  function clearYear() {
    setYear('')
    window.setTimeout(() => document.getElementById('graduationYear')?.focus(), 0)
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (submitting) return

    const fieldErrors: FieldErrors = {}
    if (name.trim() === '') fieldErrors.name = fieldMessages.nameRequired
    else if (name.trim().length > 200) fieldErrors.name = fieldMessages.nameTooLong
    if (Object.keys(fieldErrors).length > 0) {
      refuse(fieldErrors)
      return
    }

    setSubmitting(true)
    try {
      const saved = await updateProfile({ name: name.trim(), programme, graduationYear: year === '' ? null : Number(year) })
      setStudent(saved) // The Dashboard greeting uses the new name straight away
      navigate('/profile', { state: { toast: accountMessages.profileSaved } })
    } catch (error) {
      if (error instanceof ApiError && error.result === 'InvalidProfile') refuse(error.fieldErrors)
      else if (error instanceof ApiError && error.result === 'ProfileNotFound') showUnavailable()
      else if (!(error instanceof ApiError && error.status === 401)) setFailure({ error, changeMayHaveSaved: true })
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="page-content account-page">
      {heading}

      <form className="account-content" onSubmit={submit} noValidate>
        {refused > 0 && <Banner key={refused} type="error" message={accountMessages.profileNotSaved} />}
        <Field id="name" label="Name" autoComplete="name" value={name} onChange={setName} error={errors.name} />
        <dl className="account-details">
          <div className="account-detail">
            <dt>Email</dt>
            <dd>{email}</dd>
          </div>
        </dl>
        <Field id="programme" label="Study programme" kind="select" options={options.programmes} value={programme}
          onChange={setProgramme} error={errors.programme} />
        <Field id="graduationYear" label="Graduation year (optional)" kind="select" options={yearOptions} value={year}
          onChange={setYear} error={errors.graduationYear} />
        {year !== '' && <button type="button" className="btn-text self-start" onClick={clearYear}>Clear year</button>}
        <button type="submit" className="btn btn-primary w-full">Save changes</button>
        <Link className="btn btn-secondary w-full" to="/profile">Cancel</Link>
      </form>
    </div>
  )
}
