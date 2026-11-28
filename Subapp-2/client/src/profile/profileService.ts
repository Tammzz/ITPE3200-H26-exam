import { apiRequest } from '../api/client'
import type { ProfileOptionsResponse, ProfileResponse, ProfileUpdateRequest } from '../api/types'

// The signed-in student's profile and account (/api/me), and the lists the registration and profile forms offer.

export const getProfile = () => apiRequest<ProfileResponse>('/api/me/profile')

export const updateProfile = (request: ProfileUpdateRequest) =>
  apiRequest<ProfileResponse>('/api/me/profile', { method: 'PUT', body: request })

export const deleteAccount = () => apiRequest<void>('/api/me', { method: 'DELETE' })

export const getProfileOptions = () => apiRequest<ProfileOptionsResponse>('/api/options/profile')
