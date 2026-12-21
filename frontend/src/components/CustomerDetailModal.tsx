import { useCallback } from 'react'
import { getCustomerRentals } from '../api/customersApi'
import { useApiData } from '../hooks/useApiData'
import type { Customer, CustomerDebt } from '../types'
import { formatDate } from '../utils/format'
import { EmptyState, ErrorState, LoadingState } from './DataStates'
import { DebtList } from './DebtList'
import { Modal } from './Modal'
import { RentalTable } from './RentalTable'

interface CustomerDetailModalProps {
  customer: Customer
  onChanged: () => void
  onClose: () => void
}

/** Müşterinin açık borçları ve bütün kiralama geçmişi */
export function CustomerDetailModal({ customer, onChanged, onClose }: CustomerDetailModalProps) {
  const loadRentals = useCallback(() => getCustomerRentals(customer.id), [customer.id])
  const { data: rentals, error, isLoading, reload } = useApiData(loadRentals)

  const customerName = `${customer.firstName} ${customer.lastName}`
  const debts = rentals?.filter((rental) => rental.paymentStatus === 'Debt') ?? []
  const customerDebt: CustomerDebt = {
    customerId: customer.id,
    customerName,
    totalDebt: debts.reduce((sum, debt) => sum + (debt.totalAmount ?? 0), 0),
    rentals: debts,
  }

  function handleCollected() {
    reload()
    onChanged()
  }

  return (
    <Modal
      title={customerName}
      description={`${customer.phone ?? 'Telefon yok'} · ${formatDate(customer.createdAt)} tarihinde eklendi`}
      size="large"
      onClose={onClose}
    >
      <div className="form">
        {isLoading && <LoadingState />}
        {error && <ErrorState message={error} onRetry={reload} />}
        {debts.length > 0 && <DebtList debts={[customerDebt]} onCollected={handleCollected} />}
        {rentals?.length === 0 && <EmptyState title="Henüz kiralama yok" />}
        {rentals && rentals.length > 0 && <RentalTable rentals={rentals} hideCustomer />}
      </div>
    </Modal>
  )
}
