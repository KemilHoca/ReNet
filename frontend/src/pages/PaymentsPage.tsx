import { useCallback, useState } from 'react'
import { getPayments } from '../api/paymentsApi'
import { getDebts } from '../api/reportsApi'
import { AppHeader } from '../components/AppHeader'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { DebtList } from '../components/DebtList'
import { Pagination } from '../components/Pagination'
import { PaymentTable } from '../components/PaymentTable'
import { useApiData } from '../hooks/useApiData'

export function PaymentsPage() {
  const [page, setPage] = useState(1)
  const loadPayments = useCallback(() => getPayments(page), [page])
  const payments = useApiData(loadPayments)
  const debts = useApiData(getDebts)

  function reloadAll() {
    payments.reload()
    debts.reload()
  }

  return (
    <>
      <AppHeader title="Ödemeler" description="Açık borçlar ve tahsilat hareketleri" />

      <section className="section">
        <header className="section-header"><h2>Açık borçlar</h2></header>
        {debts.isLoading && <LoadingState />}
        {debts.error && <ErrorState message={debts.error} onRetry={debts.reload} />}
        {debts.data?.length === 0 && <EmptyState title="Açık borç yok" text="Bütün müşteriler ödemelerini tamamlamış." />}
        {debts.data && <DebtList debts={debts.data} onCollected={reloadAll} />}
      </section>

      <section className="section">
        <header className="section-header"><h2>Tahsilat hareketleri</h2></header>
        {payments.isLoading && <LoadingState />}
        {payments.error && <ErrorState message={payments.error} onRetry={payments.reload} />}
        {payments.data?.items.length === 0 && <EmptyState title="Henüz tahsilat yok" />}
        {payments.data && payments.data.items.length > 0 && (
          <div className="card card-flush">
            <PaymentTable payments={payments.data.items} />
            <Pagination page={page} pageSize={payments.data.pageSize} totalCount={payments.data.totalCount} onChange={setPage} />
          </div>
        )}
      </section>
    </>
  )
}
