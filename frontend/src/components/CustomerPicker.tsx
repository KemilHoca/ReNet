import { Search } from 'lucide-react'
import { useCallback, useState } from 'react'
import { searchCustomers } from '../api/customersApi'
import { useApiData } from '../hooks/useApiData'
import type { Customer } from '../types'
import { formatMoney } from '../utils/format'
import { EmptyState, ErrorState, LoadingState } from './DataStates'

interface CustomerPickerProps {
  selectedId: number | null
  onSelect: (customer: Customer) => void
}

/** Kayıtlı müşteriler arasında arama ve seçim */
export function CustomerPicker({ selectedId, onSelect }: CustomerPickerProps) {
  const [search, setSearch] = useState('')
  const loadCustomers = useCallback(() => searchCustomers(search), [search])
  const { data: customers, error, isLoading, reload } = useApiData(loadCustomers)

  return (
    <>
      <div className="search-box">
        <Search size={17} aria-hidden="true" />
        <input
          type="search" placeholder="Ad, soyad veya telefon ara" aria-label="Müşteri ara"
          value={search} onChange={(event) => setSearch(event.target.value)} autoFocus
        />
      </div>
      <div className="picker-list">
        {isLoading && <LoadingState />}
        {error && <ErrorState message={error} onRetry={reload} />}
        {customers?.length === 0 && <EmptyState title="Müşteri bulunamadı" text="Yeni müşteri ekleyebilirsiniz." />}
        {customers?.map((customer) => (
          <button
            key={customer.id} type="button" className="picker-item"
            aria-pressed={customer.id === selectedId} disabled={customer.hasOpenRental}
            onClick={() => onSelect(customer)}
          >
            <span>
              <strong>{customer.firstName} {customer.lastName}</strong>
              <span className="muted">{customer.phone ?? 'Telefon yok'}</span>
            </span>
            {customer.hasOpenRental && <span className="tag">Aktif kiralaması var</span>}
            {customer.totalDebt > 0 && <span className="text-danger">{formatMoney(customer.totalDebt)} borç</span>}
          </button>
        ))}
      </div>
    </>
  )
}
