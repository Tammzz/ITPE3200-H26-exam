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
export type RoomOptionsResponse = Schemas['RoomOptionsResponse']
export type LocationOptionsResponse = Schemas['LocationOptionsResponse']
export type ActivityOptionsResponse = Schemas['ActivityOptionsResponse']
export type ProgrammeOption = Schemas['ProgrammeOption']
export type RoomSearchResponse = Schemas['RoomSearchResponse']
export type RoomResponse = Schemas['RoomResponse']
export type TimelineBlock = Schemas['TimelineBlock']
export type BookingResponse = Schemas['BookingResponse']
export type BookingRoom = Schemas['BookingRoom']
export type NewBookingRequest = Schemas['NewBookingRequest']
export type BookingDetailsRequest = Schemas['BookingDetailsRequest']
export type BookingCreatedResponse = Schemas['BookingCreatedResponse']
export type BookingVisibility = NonNullable<Schemas['BookingVisibility']>
export type ActivitySearchResponse = Schemas['ActivitySearchResponse']
export type ActivityListItem = Schemas['ActivityListItem']
export type ActivityPreviewResponse = Schemas['ActivityPreviewResponse']
export type ParticipationResponse = Schemas['ParticipationResponse']
export type BookingMembersResponse = Schemas['BookingMembersResponse']
export type BookingMember = Schemas['BookingMember']
export type ChatResponse = Schemas['ChatResponse']
export type ChatMessage = Schemas['ChatMessage']
export type ChatAccess = Schemas['ChatAccess']
