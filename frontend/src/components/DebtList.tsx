import { Wallet } from 'lucide-react'
import { useState } from 'react'
import { useToast } from '../hooks/useToast'
import type { CustomerDebt, Rental } from '../types'
import { formatDateTime, formatDuration, formatMoney } from '../utils/format'
import { DebtPaymentModal } from './DebtPaymentModal'

interface DebtListProps {
  debts: CustomerDebt[]
  onCollected: () => void
}

interface Selection {
  customer: CustomerDebt
  rentals: Rental[]
}

/** Müşteri bazında açık borçlar; tek borç veya hepsi birden kapatılabilir. */
export function DebtList({ debts, onCollected }: DebtListProps) {
  const [selection, setSelection] = useState<Selection | null>(null)
  const showToast = useToast()

  function handleCollected() {
    setSelection(null)
    showToast('success', 'Borç tahsil edildi.')
    onCollected()
  }

  return (
    <div className="debt-list">
      {debts.map((customer) => (
        <section key={customer.customerId} className="card debt-card">
          <header>
            <div>
              <h3>{customer.customerName}</h3>
              <span className="muted">{customer.rentals.length} açık borç</span>
            </div>
            <strong className="numeric">{formatMoney(customer.totalDebt)}</strong>
            <button type="button" className="button button-primary" onClick={() => setSelection({ customer, rentals: customer.rentals })}>
              <Wallet size={16} /> {customer.rentals.length > 1 ? 'Tümünü kapat' : 'Borcu kapat'}
            </button>
          </header>
          {customer.rentals.length > 1 && (
            <ul>
              {customer.rentals.map((rental) => (
                <li key={rental.id}>
                  <span>
                    {rental.computerName} · {formatDateTime(rental.startedAt)}
                    <span className="cell-note numeric">{formatDuration(rental.billableSeconds)} kullanım</span>
                  </span>
                  <span className="numeric">{formatMoney(rental.totalAmount ?? 0)}</span>
                  <button type="button" className="button button-small" onClick={() => setSelection({ customer, rentals: [rental] })}>
                    Bu borcu kapat
                  </button>
                </li>
              ))}
            </ul>
          )}
        </section>
      ))}
      {selection && (
        <DebtPaymentModal
          customerId={selection.customer.customerId}
          customerName={selection.customer.customerName}
          debts={selection.rentals}
          onCollected={handleCollected}
          onClose={() => setSelection(null)}
        />
      )}
    </div>
  )
}
