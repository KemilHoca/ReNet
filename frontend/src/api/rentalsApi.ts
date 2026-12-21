import type { PagedResult, Rental, RentalStatus } from '../types'
import { api } from './client'

export function getRentals(status: RentalStatus | '', page: number) {
  const query = new URLSearchParams({ page: String(page) })
  if (status) query.set('status', status)
  return api.get<PagedResult<Rental>>(`/rentals/getRentals?${query}`)
}

export function startRental(computerId: number, customerId: number, acceptDebtWarning: boolean) {
  return api.post<Rental>('/rentals/postStart', { computerId, customerId, acceptDebtWarning })
}

export type RentalAction = 'cancel' | 'pause' | 'resume' | 'complete' | 'lock' | 'unlock' | 'restart' | 'shutdown'

const ACTION_PATHS: Record<RentalAction, string> = {
  cancel: 'postCancel',
  pause: 'postPause',
  resume: 'postResume',
  complete: 'postComplete',
  lock: 'postLock',
  unlock: 'postUnlock',
  restart: 'postRestart',
  shutdown: 'postShutdown',
}

/** Gövde istemeyen bütün kiralama işlemleri, örneğin POST /rentals/{id}/postLock */
export function runRentalAction(id: number, action: RentalAction) {
  return api.post<Rental>(`/rentals/${id}/${ACTION_PATHS[action]}`)
}
