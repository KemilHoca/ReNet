import type { Computer, PaymentStatus, RentalStatus } from '../types'
import { computerStatusLabels, rentalStatusLabels } from '../utils/labels'
import { StatusBadge } from './StatusBadge'

const computerTones = { Off: 'neutral', InUse: 'primary', Paused: 'warning' } as const

const rentalTones = {
  Active: 'primary',
  Paused: 'warning',
  AwaitingPayment: 'warning',
  Completed: 'success',
  Cancelled: 'neutral',
} as const

export function ComputerStatusBadge({ computer }: { computer: Computer }) {
  return <StatusBadge tone={computerTones[computer.status]} label={computerStatusLabels[computer.status]} />
}

export function RentalStatusBadge({ status }: { status: RentalStatus }) {
  return <StatusBadge tone={rentalTones[status]} label={rentalStatusLabels[status]} />
}

export function PaymentStatusBadge({ status }: { status: PaymentStatus }) {
  if (status === 'None') return <span className="muted">—</span>
  if (status === 'Debt') return <StatusBadge tone="danger" label="Borç" />
  return <StatusBadge tone="success" label="Ödendi" />
}

/** Silinmiş kayıtların geçmişteki adının yanında görünür. */
export function ArchivedTag({ isArchived }: { isArchived: boolean }) {
  if (!isArchived) return null
  return <span className="tag">Arşiv</span>
}
