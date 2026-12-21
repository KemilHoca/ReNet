import { Play, TriangleAlert, UserPlus } from 'lucide-react'
import { useState } from 'react'
import { getErrorMessage } from '../api/client'
import { startRental } from '../api/rentalsApi'
import type { Computer, Customer } from '../types'
import { formatMoney } from '../utils/format'
import { CustomerForm } from './CustomerForm'
import { CustomerPicker } from './CustomerPicker'
import { FormError } from './FormError'
import { Modal } from './Modal'

interface RentalFormProps {
  computer: Computer
  onStarted: () => void
  onClose: () => void
}

/** Müşteri seçme (veya ekleme) ve kiralamayı başlatma penceresi */
export function RentalForm({ computer, onStarted, onClose }: RentalFormProps) {
  const [customer, setCustomer] = useState<Customer | null>(null)
  const [isAddingCustomer, setIsAddingCustomer] = useState(false)
  const [error, setError] = useState('')
  const [isStarting, setIsStarting] = useState(false)

  const hasDebt = customer !== null && customer.totalDebt > 0

  function handleCustomerReady(newCustomer: Customer) {
    setCustomer(newCustomer)
    setIsAddingCustomer(false)
  }

  async function handleStart() {
    if (!customer) return
    setIsStarting(true)
    setError('')
    try {
      // Borç uyarısı ekranda gösterildiği için düğmeye basmak onay anlamına gelir.
      await startRental(computer.id, customer.id, hasDebt)
      onStarted()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsStarting(false)
    }
  }

  const description = `${computer.salonName} · saatlik ${formatMoney(computer.hourlyRate)}`

  if (isAddingCustomer) {
    return (
      <Modal title="Yeni müşteri" description={`${computer.name} için`} onClose={onClose}>
        <CustomerForm onDone={handleCustomerReady} onCancel={() => setIsAddingCustomer(false)} />
      </Modal>
    )
  }

  return (
    <Modal title={`${computer.name} için kiralama başlat`} description={description} onClose={onClose}>
      <div className="form">
        <CustomerPicker selectedId={customer?.id ?? null} onSelect={setCustomer} />
        <button type="button" className="button" onClick={() => setIsAddingCustomer(true)}>
          <UserPlus size={17} /> Yeni müşteri ekle
        </button>
        {customer && (
          <p className="selected-customer">
            Seçilen müşteri: <strong>{customer.firstName} {customer.lastName}</strong>
          </p>
        )}
        {hasDebt && (
          <div className="notice notice-warning" role="alert">
            <TriangleAlert size={18} />
            <span>Bu müşterinin {formatMoney(customer.totalDebt)} ödenmemiş borcu var. Yine de başlatabilir veya vazgeçebilirsiniz.</span>
          </div>
        )}
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={onClose}>Vazgeç</button>
          <button type="button" className="button button-primary" disabled={!customer || isStarting} onClick={handleStart}>
            <Play size={17} /> {hasDebt ? 'Borca rağmen başlat' : 'Kiralamayı başlat'}
          </button>
        </footer>
      </div>
    </Modal>
  )
}
