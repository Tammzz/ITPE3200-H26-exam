import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { ProfileOptionsResponse, ProfileResponse } from '../api/types'
import { accountMessages } from '../auth/accountMessages'
import { useAuth } from '../auth/AuthContext'
import { stateText } from '../auth/returnPath'
import Banner from '../shared/Banner'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import Modal from '../shared/Modal'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import { deleteAccount, getProfile, getProfileOptions } from './profileService'

// The deletion blockers, with My bookings as a link inside the sentence.
const blockers: Record<string, string> = {
  CheckedIn: accountMessages.deleteBlockedCheckedIn,
  OrganisesUnfinishedBooking: accountMessages.deleteBlockedOrganiser,
}

/* My profile (Figma Account / profile, profile-no-year, saved, saved-no-year, profile-delete, delete-confirm and
   delete-blocked-*), as Subapp 1's: the saved details, then Edit profile, Change password, Sign out and the
   Delete account section.
   Delete account opens /profile/delete, this page with the confirmation dialog over it, so the dialog has its own
   address as in Subapp 1 and Back closes it. Keep account and Escape return to the Delete account button. */
export default function ProfilePage({ deleteDialog = false }: { deleteDialog?: boolean }) {
  usePageTitle(deleteDialog ? 'Delete your account?' : 'My profile')
  const { signOut, endSession, showUnavailable } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()

  const [profile, setProfile] = useState<ProfileResponse | null>(null)
  const [options, setOptions] = useState<ProfileOptionsResponse | null>(null)
  const [failure, setFailure] = useState<unknown>(null)
  const [deleteFailed, setDeleteFailed] = useState(false)
  const [deleting, setDeleting] = useState(false)
  const [toast, dismissToast] = useOneOffNotice('toast')
  const [blocker] = useOneOffNotice('deleteBlocked')

  useEffect(() => {
    Promise.all([getProfile(), getProfileOptions()])
      .then(([loadedProfile, loadedOptions]) => {
        setProfile(loadedProfile)
        setOptions(loadedOptions)
      })
      .catch((error: unknown) => {
        if (error instanceof ApiError && error.result === 'ProfileNotFound') showUnavailable()
        else setFailure(error)
      })
  }, [showUnavailable])

  /* Back from the dialog: focus returns to Delete account, where the student was. It waits a moment, because the
     page behind the dialog is still inert while the dialog closes, and an inert button can't take focus. */
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!profile || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [profile, returnFocus, location.key])

  if (failure) return <ApiErrorPage error={failure} changeMayHaveSaved={deleteFailed} />
  // The heading shows straight away, so focus can move to it while the page loads its data.
  const heading = (
    <div className="page-heading">
      <h1>My profile</h1>
      <p className="page-lead">Your account and study details.</p>
    </div>
  )
  if (!profile) return <div className="page-content account-page">{heading}</div>

  const programmeLabel = options?.programmes.find(option => option.value === profile.programme)?.label ?? profile.programme
  const details = [
    ['Name', profile.name],
    ['Email', profile.email],
    ['Study programme', programmeLabel],
    ['Graduation year (optional)', profile.graduationYear?.toString() ?? 'Not provided'],
  ]

  const keepAccount = () => navigate('/profile', { state: { focus: 'delete-account' } })

  /* Delete account in the dialog. The API checks the blockers inside its transaction. A blocker shows on
     My profile, and nothing changed. After deletion this browser signs out and Sign in says so. */
  async function confirmDelete() {
    if (deleting) return
    setDeleting(true)
    try {
      await deleteAccount()
      endSession(accountMessages.accountDeleted)
    } catch (error) {
      if (error instanceof ApiError && error.result && blockers[error.result]) {
        navigate('/profile', { state: { deleteBlocked: error.result } })
      } else if (error instanceof ApiError && error.result === 'ProfileNotFound') {
        showUnavailable()
      } else if (!(error instanceof ApiError && error.status === 401)) {
        setDeleteFailed(true)
        setFailure(error)
      }
    } finally {
      setDeleting(false)
    }
  }

  return (
    <>
      <div className="page-content account-page">
        {heading}

        <div className="account-content">
          {toast && !deleteDialog && <Toast message={toast} onDismiss={dismissToast} />}
          {blocker && blockers[blocker] && !deleteDialog && (
            <Banner type="error" message={blockers[blocker]} link={{ text: accountMessages.myBookings, to: '/bookings' }} />
          )}

          <dl className="account-details">
            {details.map(([label, value]) => (
              <div className="account-detail" key={label}>
                <dt>{label}</dt>
                <dd>{value}</dd>
              </div>
            ))}
          </dl>

          <Link className="btn btn-primary w-full" to="/profile/edit">Edit profile</Link>
          <Link className="btn btn-secondary w-full" to="/profile/password">Change password</Link>
          <button type="button" className="btn btn-secondary w-full" onClick={signOut}>Sign out</button>

          <hr className="account-divider" />
          <p className="account-note">Deleting your account signs you out on every device and can’t be undone.</p>
          <Link className="btn btn-secondary w-full" id="delete-account" to="/profile/delete">Delete account</Link>
        </div>
      </div>

      {deleteDialog && (
        <Modal titleId="delete-dialog-title" onClose={keepAccount}>
          <MessagePanel type="dialog" title="Delete your account?" titleId="delete-dialog-title" focusTitle
            details={['You’ll be signed out on every device. You can’t undo this.']}
            description="You leave the bookings you’ve joined, and your pending invitations are removed. Past bookings and chat messages stay, shown as Deleted user."
            actions={
              <>
                <button type="button" className="btn btn-primary w-full" onClick={confirmDelete}>Delete account</button>
                <Link className="btn btn-secondary w-full" to="/profile" state={{ focus: 'delete-account' }}>Keep account</Link>
              </>
            } />
        </Modal>
      )}
    </>
  )
}
