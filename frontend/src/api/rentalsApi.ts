import type { PagedResult, Rental, RentalStatus } from '../types'
import { api } from './client'

export function getRentals(status: RentalStatus | '', page: number) {
  const query = new URLSearchParams({ page: String(page) })
  if (status) query.set('status', status)
  return api.get<PagedResult<Rental>>(`/rentals?${query}`)
}

export function startRental(computerId: number, customerId: number, acceptDebtWarning: boolean) {
  return api.post<Rental>('/rentals/start', { computerId, customerId, acceptDebtWarning })
}

export type RentalAction = 'cancel' | 'pause' | 'resume' | 'complete' | 'lock' | 'unlock' | 'restart' | 'shutdown'

/** Gövde istemeyen bütün kiralama işlemleri: POST /rentals/{id}/{action} */
export function runRentalAction(id: number, action: RentalAction) {
  return api.post<Rental>(`/rentals/${id}/${action}`)
}
