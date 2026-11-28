import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import { accountMessages, fieldMessages, passwordChangeBanner } from '../auth/accountMessages'
import { changePassword } from '../auth/accountService'
import { useAuth } from '../auth/AuthContext'
import Banner from '../shared/Banner'
import Field from '../shared/Field'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'

/* Change password (Figma Account / password, password-error, password-required, password-length, password-common
   and password-saved), as Subapp 1's. After a refusal both boxes are empty again, because a password is never
   shown again. A change ends every session, this one included, so Sign in opens with
   "Password changed. Sign in again." */
export default function ChangePasswordPage() {
  usePageTitle('Change password')
  const { endSession, showUnavailable } = useAuth()

  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [errors, setErrors] = useState<FieldErrors>({})
  const [banner, setBanner] = useState<string | null>(null)
  const [attempt, setAttempt] = useState(0)
  const [submitting, setSubmitting] = useState(false)
  const [failure, setFailure] = useState<unknown>(null)

  if (failure) return <ApiErrorPage error={failure} changeMayHaveSaved />

  function refuse(fieldErrors: FieldErrors, message: string) {
    setErrors(fieldErrors)
    setBanner(message)
    setAttempt(count => count + 1)
    setCurrentPassword('')
    setNewPassword('')
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (submitting) return

    const fieldErrors: FieldErrors = {}
    if (currentPassword === '') fieldErrors.currentPassword = fieldMessages.currentPasswordRequired
    if (newPassword === '') fieldErrors.newPassword = fieldMessages.newPasswordRequired
    else if (newPassword.length < 15 || newPassword.length > 128) fieldErrors.newPassword = fieldMessages.passwordLength
    if (Object.keys(fieldErrors).length > 0) {
      refuse(fieldErrors, passwordChangeBanner(fieldErrors))
      return
    }

    setSubmitting(true)
    try {
      await changePassword({ currentPassword, newPassword })
      endSession(accountMessages.passwordChanged)
    } catch (error) {
      if (error instanceof ApiError && error.result === 'WrongCurrentPassword') refuse({}, accountMessages.wrongCurrentPassword)
      else if (error instanceof ApiError && error.result === 'InvalidFields') refuse(error.fieldErrors, passwordChangeBanner(error.fieldErrors))
      else if (error instanceof ApiError && error.result === 'AccountNotFound') showUnavailable()
      else if (!(error instanceof ApiError && error.status === 401)) setFailure(error)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Change password</h1>
        <p className="page-lead">Changing your password signs you out on every device.</p>
      </div>

      <form className="account-content" onSubmit={submit} noValidate>
        {banner && <Banner key={attempt} type="error" message={banner} />}
        <Field id="currentPassword" label="Current password" kind="password" autoComplete="current-password"
          value={currentPassword} onChange={setCurrentPassword} error={errors.currentPassword} />
        <Field id="newPassword" label="New password (15–128 characters)" kind="password" autoComplete="new-password"
          value={newPassword} onChange={setNewPassword} error={errors.newPassword} />
        <button type="submit" className="btn btn-primary w-full">Change password</button>
        <Link className="btn btn-secondary w-full" to="/profile">Cancel</Link>
      </form>
    </div>
  )
}
