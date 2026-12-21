import type { CurrentUser } from '../types'
import { api } from './client'

export function login(username: string, password: string) {
  return api.post<CurrentUser>('/auth/postLogin', { username, password })
}

export function logout() {
  return api.post<void>('/auth/postLogout')
}

export function getCurrentUser() {
  return api.get<CurrentUser>('/auth/getMe')
}

export function changePassword(currentPassword: string, newPassword: string, newPasswordRepeat: string) {
  return api.post<CurrentUser>('/auth/postChangePassword', { currentPassword, newPassword, newPasswordRepeat })
}
