import { Square, Wallet } from 'lucide-react'
import { useCallback, useState } from 'react'
import { getRentals } from '../api/rentalsApi'
import { AppHeader } from '../components/AppHeader'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { Pagination } from '../components/Pagination'
import { RentalTable } from '../components/RentalTable'
import { useApiData } from '../hooks/useApiData'
import { useRentalWorkflow } from '../hooks/useRentalWorkflow'
import type { Rental, RentalStatus } from '../types'
import { rentalStatusLabels } from '../utils/labels'

const REFRESH_MS = 10000

export function RentalsPage() {
  const [status, setStatus] = useState<RentalStatus | ''>('')
  const [page, setPage] = useState(1)
  const loadRentals = useCallback(() => getRentals(status, page), [status, page])
  const { data, error, isLoading, reload } = useApiData(loadRentals, REFRESH_MS)
  const workflow = useRentalWorkflow(reload)

  function renderActions(rental: Rental) {
    if (rental.status === 'AwaitingPayment') {
      return (
        <button type="button" className="button button-small button-primary" onClick={() => workflow.pay(rental)}>
          <Wallet size={15} /> Tahsil et
        </button>
      )
    }
    if (rental.status === 'Active' || rental.status === 'Paused') {
      return (
        <button type="button" className="button button-small" onClick={() => workflow.end(rental)}>
          <Square size={14} /> Sonlandır
        </button>
      )
    }
    return null
  }

  return (
    <>
      <AppHeader title="Kiralamalar" description="Süren ve geçmiş bütün oturumlar" />

      <div className="toolbar">
        <select
          aria-label="Duruma göre filtrele" value={status}
          onChange={(event) => { setStatus(event.target.value as RentalStatus | ''); setPage(1) }}
        >
          <option value="">Bütün durumlar</option>
          {Object.entries(rentalStatusLabels).map(([value, label]) => <option key={value} value={value}>{label}</option>)}
        </select>
      </div>

      {isLoading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={reload} />}
      {data?.items.length === 0 && <EmptyState title="Kiralama kaydı yok" text="Genel Bakış ekranından kiralama başlatabilirsiniz." />}
      {data && data.items.length > 0 && (
        <div className="card card-flush">
          <RentalTable rentals={data.items} renderActions={renderActions} />
          <Pagination page={page} pageSize={data.pageSize} totalCount={data.totalCount} onChange={setPage} />
        </div>
      )}

      {workflow.dialogs}
    </>
  )
}
