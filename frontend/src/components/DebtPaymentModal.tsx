import { useState } from 'react'
import { getErrorMessage } from '../api/client'
import { collectDebts } from '../api/paymentsApi'
import type { Rental, SettlementOption } from '../types'
import { formatMoney } from '../utils/format'
import { FormError } from './FormError'
import { Modal } from './Modal'
import { PaymentOptions } from './PaymentOptions'

interface DebtPaymentModalProps {
  customerId: number
  customerName: string
  /** Kapatılacak borçlar: tek bir borç veya hepsi */
  debts: Rental[]
  onCollected: () => void
  onClose: () => void
}

export function DebtPaymentModal({ customerId, customerName, debts, onCollected, onClose }: DebtPaymentModalProps) {
  const [method, setMethod] = useState<SettlementOption | null>(null)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  const total = debts.reduce((sum, debt) => sum + (debt.totalAmount ?? 0), 0)

  async function handleSave() {
    if (!method || method === 'Debt') return
    setIsSaving(true)
    setError('')
    try {
      const rentalIds = debts.map((debt) => debt.id)
      await collectDebts(customerId, rentalIds, method)
      onCollected()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  return (
    <Modal title="Borç tahsilatı" description={customerName} onClose={onClose}>
      <div className="form">
        <div className="payment-total">
          <span>{debts.length === 1 ? 'Tek borç' : `${debts.length} borcun toplamı`}</span>
          <strong>{formatMoney(total)}</strong>
        </div>
        <PaymentOptions value={method} allowDebt={false} onChange={setMethod} />
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={onClose}>Vazgeç</button>
          <button type="button" className="button button-primary" disabled={!method || isSaving} onClick={handleSave}>
            Borcu kapat
          </button>
        </footer>
      </div>
    </Modal>
  )
}
