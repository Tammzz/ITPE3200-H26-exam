import type { components } from './schema'

/* Short names for the API's DTOs. schema.d.ts is generated from the API's OpenAPI document with
   "npm run types" while the API runs (see the README). Whoever changes a DTO regenerates it and commits it with the
   change, so a renamed field breaks "npm run build" instead of a page. */
type Schemas = components['schemas']

export type SignInResponse = Schemas['SignInResponse']
export type LoginRequest = Schemas['LoginRequest']
export type RegisterRequest = Schemas['RegisterRequest']
export type PasswordChangeRequest = Schemas['PasswordChangeRequest']
export type ProfileResponse = Schemas['ProfileResponse']
export type ProfileUpdateRequest = Schemas['ProfileUpdateRequest']
export type ProfileOptionsResponse = Schemas['ProfileOptionsResponse']
export type OptionItem = Schemas['OptionItem']
export type BookingListResponse = Schemas['BookingListResponse']
export type BookingListItem = Schemas['BookingListItem']
