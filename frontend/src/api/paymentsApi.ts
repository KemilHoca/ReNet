import type { PagedResult, Payment, PaymentMethod, SettlementOption } from '../types'
import { api } from './client'

export function getPayments(page: number) {
  return api.get<PagedResult<Payment>>(`/payments?page=${page}`)
}

export function collectPayment(rentalId: number, option: SettlementOption) {
  return api.post<void>('/payments/collect', { rentalId, option })
}

/** rentalIds boşsa müşterinin bütün borçları kapatılır. */
export function collectDebts(customerId: number, rentalIds: number[], method: PaymentMethod) {
  return api.post<Payment>('/payments/collect-debts', { customerId, rentalIds, method })
}
