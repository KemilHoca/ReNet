import type { ReactNode } from 'react'
import type { Rental } from '../types'
import { formatDateTime, formatDuration, formatMoney } from '../utils/format'
import { ArchivedTag, PaymentStatusBadge, RentalStatusBadge } from './RentalBadges'
import { RentalTimer } from './RentalTimer'

interface RentalTableProps {
  rentals: Rental[]
  hideCustomer?: boolean
  /** Satır sonundaki işlem düğmeleri */
  renderActions?: (rental: Rental) => ReactNode
}

/** Kiralama listesi. Kiralamalar sayfası, Genel Bakış ve müşteri geçmişi aynı tabloyu kullanır. */
export function RentalTable({ rentals, hideCustomer, renderActions }: RentalTableProps) {
  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Bilgisayar</th>
            {!hideCustomer && <th>Müşteri</th>}
            <th>Başlangıç</th>
            <th className="align-right">Süre</th>
            <th className="align-right">Ücret</th>
            <th>Durum</th>
            <th>Ödeme</th>
            {renderActions && <th><span className="visually-hidden">İşlemler</span></th>}
          </tr>
        </thead>
        <tbody>
          {rentals.map((rental) => (
            <tr key={rental.id}>
              <td>
                <strong>{rental.computerName}</strong> <ArchivedTag isArchived={rental.computerArchived} />
                <span className="cell-note">
                  {rental.salonName} · {rental.salonPort} <ArchivedTag isArchived={rental.salonArchived} />
                </span>
              </td>
              {!hideCustomer && (
                <td>{rental.customerName} <ArchivedTag isArchived={rental.customerArchived} /></td>
              )}
              <td>{formatDateTime(rental.startedAt)}</td>
              <td className="align-right numeric">
                {rental.status === 'Active' ? <RentalTimer rental={rental} /> : formatDuration(rental.billableSeconds)}
              </td>
              <td className="align-right numeric">
                {formatMoney(rental.totalAmount ?? rental.liveAmount)}
                <span className="cell-note">{formatMoney(rental.hourlyRate)}/sa</span>
              </td>
              <td><RentalStatusBadge status={rental.status} /></td>
              <td><PaymentStatusBadge status={rental.paymentStatus} /></td>
              {renderActions && <td className="cell-actions">{renderActions(rental)}</td>}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
