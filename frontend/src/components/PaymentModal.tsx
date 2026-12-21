import { useState } from 'react'
import { getErrorMessage } from '../api/client'
import { collectPayment } from '../api/paymentsApi'
import type { Rental, SettlementOption } from '../types'
import { formatDuration, formatMoney, formatNumber } from '../utils/format'
import { FormError } from './FormError'
import { Modal } from './Modal'
import { PaymentOptions } from './PaymentOptions'

interface PaymentModalProps {
  /** Sonlandırılmış, tahsilat bekleyen kiralama */
  rental: Rental
  onSettled: (option: SettlementOption) => void
  onClose: () => void
}

/** Oturum sonu tahsilat ekranı. Hem yönetim panelinde hem simülasyonda kullanılır. */
export function PaymentModal({ rental, onSettled, onClose }: PaymentModalProps) {
  const [option, setOption] = useState<SettlementOption | null>(null)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function handleSave() {
    if (!option) return
    setIsSaving(true)
    setError('')
    try {
      await collectPayment(rental.id, option)
      onSettled(option)
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  return (
    <Modal title="Tahsilat" description={`${rental.computerName} · ${rental.customerName}`} onClose={onClose}>
      <div className="form">
        <div className="payment-total">
          <span>Toplam tutar</span>
          <strong>{formatMoney(rental.totalAmount ?? 0)}</strong>
          <span className="muted numeric">
            {formatDuration(rental.billableSeconds)} kullanım · {formatMoney(rental.hourlyRate)} × {formatNumber(rental.billableSeconds)} sn ÷ 3.600
          </span>
        </div>
        <PaymentOptions value={option} allowDebt onChange={setOption} />
        <p className="muted">Kısmi ödeme alınmaz. Kayıttan sonra bilgisayar kapanır.</p>
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={onClose}>Sonra tamamla</button>
          <button type="button" className="button button-primary" disabled={!option || isSaving} onClick={handleSave}>
            {option === 'Debt' ? 'Borç olarak kaydet' : 'Tahsilatı kaydet'}
          </button>
        </footer>
      </div>
    </Modal>
  )
}
