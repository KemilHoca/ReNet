import type { Computer, ComputerStatus, PaymentMethod, Rental, RentalStatus } from '../types'

export const computerStatusLabels: Record<ComputerStatus, string> = {
  Off: 'Kapalı',
  InUse: 'Kullanımda',
  Paused: 'Duraklatıldı',
}

export const rentalStatusLabels: Record<RentalStatus, string> = {
  Active: 'Sürüyor',
  Paused: 'Duraklatıldı',
  AwaitingPayment: 'Tahsilat bekliyor',
  Completed: 'Tamamlandı',
  Cancelled: 'İptal edildi',
}

export const paymentMethodLabels: Record<PaymentMethod, string> = {
  Cash: 'Nakit',
  Card: 'Kart',
}

/** Kart ve tablolarda gösterilen kısa donanım özeti */
export function getHardwareSummary(computer: Computer): string {
  return [computer.processor, computer.gpu, computer.ram].filter(Boolean).join(' · ')
}

export function getPaymentLabel(rental: Rental): string {
  if (rental.paymentStatus === 'Paid') return 'Ödendi'
  if (rental.paymentStatus === 'Debt') return 'Borç'
  return '—'
}
