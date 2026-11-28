import type { FieldErrors } from '../api/client'

/* Banner and field wording for the account and profile pages, copied from Subapp 1's AccountMessages and
   AccountFields. The API sends field messages and result names. The banners above the forms live here,
   because the API leaves refusal texts to the client. */

export const accountMessages = {
  signInFailed: 'We could not sign you in. Check your email and password, then try again.',
  signInLocked: 'Unable to sign in. Try again in five minutes.',
  tooManyAttempts: 'Too many attempts. Wait a minute, then try again.',
  passwordChanged: 'Password changed. Sign in again.',
  accountDeleted: 'Your account was deleted.',
  registrationFailed: 'Your account was not created. Try again.',
  registered: 'Account created. You are signed in.',
  profileSaved: 'Your profile changes have been saved.',
  profileNotSaved: 'Your changes were not saved. Check the highlighted field.',
  myBookings: 'My bookings',
  deleteBlockedCheckedIn: 'You can’t delete your account yet. You’re checked in to a booking. Check out in My bookings first.',
  deleteBlockedOrganiser: 'You can’t delete your account yet. You organise a booking that hasn’t ended. Cancel or end it in My bookings first.',
  wrongCurrentPassword: 'Your password was not changed. Check your current password and try again.',
}

// Field messages the client checks itself before sending, the same texts the API uses.
export const fieldMessages = {
  emailRequired: 'Enter your email address.',
  emailInvalid: 'Enter a valid email address.',
  passwordRequired: 'Enter a password.',
  passwordLength: 'Use 15–128 characters.',
  passwordCommon: 'This password is too common. Choose a less common one.',
  signInPasswordRequired: 'Enter your password.',
  currentPasswordRequired: 'Enter your current password.',
  newPasswordRequired: 'Enter a new password.',
  nameRequired: 'Enter your name.',
  nameTooLong: 'Use 200 characters or fewer.',
  programmeRequired: 'Choose your programme.',
}

const checkField = 'Check the highlighted field and try again.'
const completeRequired = 'Complete the required fields below.'

// The messages that mean "this field was left empty". Programme has one message for empty and unknown values.
const requiredMessages = new Set([
  fieldMessages.nameRequired,
  fieldMessages.emailRequired,
  fieldMessages.passwordRequired,
  fieldMessages.programmeRequired,
  fieldMessages.currentPasswordRequired,
  fieldMessages.newPasswordRequired,
  fieldMessages.signInPasswordRequired,
])

const allRequired = (errors: FieldErrors) => Object.values(errors).every(message => requiredMessages.has(message))

// Sign in before the account is checked: only empty fields, or an email that isn't valid (with or without them).
export function signInFieldsBanner(errors: FieldErrors): string {
  return allRequired(errors) ? completeRequired : checkField
}

// Registration: required fields left empty, a password problem on its own, or anything else.
export function registrationBanner(errors: FieldErrors, emailRegistered: boolean): string {
  if (emailRegistered) return checkField
  if (allRequired(errors)) return completeRequired
  const fields = Object.keys(errors)
  if (fields.length === 1 && fields[0] === 'password') {
    return errors.password === fieldMessages.passwordCommon ? 'Choose a different password.' : 'Check your password and try again.'
  }
  return checkField
}

// Password change: a missing field comes first, then a common new password, then any other new-password problem.
export function passwordChangeBanner(errors: FieldErrors): string {
  if (Object.values(errors).some(message => requiredMessages.has(message))) return 'Enter your current password and a new password.'
  if (errors.newPassword === fieldMessages.passwordCommon) return 'Your password was not changed. Choose a different password.'
  return 'Your password was not changed. Check the new password.'
}

/* Subapp 1's email rule, checked before sending so an empty or mistyped email gets its message straight away.
   The API checks it again with .NET's EmailAddressAttribute: one @, with text before and after it. */
export function emailError(email: string): string | null {
  const trimmed = email.trim()
  if (trimmed.length === 0) return fieldMessages.emailRequired
  const at = trimmed.indexOf('@')
  const valid = trimmed.length <= 256 && at > 0 && at === trimmed.lastIndexOf('@') && at < trimmed.length - 1
  return valid ? null : fieldMessages.emailInvalid
}
