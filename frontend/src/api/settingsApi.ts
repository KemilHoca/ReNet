import type { Settings } from '../types'
import { api } from './client'

export function getSettings() {
  return api.get<Settings>('/settings/getSettings')
}

export function updateSettings(settings: Settings) {
  return api.put<Settings>('/settings/putSettings', settings)
}
