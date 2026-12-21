import type { CurrentUser } from '../types'
import { api } from './client'

export function login(username: string, password: string) {
  return api.post<CurrentUser>('/auth/login', { username, password })
}

export function logout() {
  return api.post<void>('/auth/logout')
}

export function getCurrentUser() {
  return api.get<CurrentUser>('/auth/me')
}

export function changePassword(currentPassword: string, newPassword: string, newPasswordRepeat: string) {
  return api.post<CurrentUser>('/auth/change-password', { currentPassword, newPassword, newPasswordRepeat })
}
