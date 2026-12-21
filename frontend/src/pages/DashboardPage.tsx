import { HandCoins, NotebookPen, ReceiptText } from 'lucide-react'
import { Link } from 'react-router-dom'
import { getComputers } from '../api/computersApi'
import { getDashboardSummary } from '../api/reportsApi'
import { getSalons } from '../api/salonsApi'
import { AppHeader } from '../components/AppHeader'
import { ComputerGrid } from '../components/ComputerGrid'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { OccupancyCard } from '../components/OccupancyCard'
import { RentalTable } from '../components/RentalTable'
import { StatCard } from '../components/StatCard'
import { useApiData } from '../hooks/useApiData'
import { useRentalWorkflow } from '../hooks/useRentalWorkflow'
import type { Rental } from '../types'
import { formatLongDate, formatMoney } from '../utils/format'

const REFRESH_MS = 5000

/** Ekranın ihtiyaç duyduğu üç veriyi birlikte okur; böylece kartlar ve toplamlar aynı ana ait olur. */
async function loadDashboard() {
  const [summary, salons, computers] = await Promise.all([getDashboardSummary(), getSalons(), getComputers()])
  return { summary, salons, computers }
}

export function DashboardPage() {
  const { data, error, isLoading, reload } = useApiData(loadDashboard, REFRESH_MS)
  const workflow = useRentalWorkflow(reload)

  if (isLoading) return <LoadingState />
  if (!data) return <ErrorState message={error} onRetry={reload} />

  const { summary, salons, computers } = data
  const openRentals: Rental[] = computers
    .map((computer) => computer.openRental)
    .filter((rental) => rental !== null)

  return (
    <>
      <AppHeader title="Genel Bakış" description={formatLongDate(new Date())} />
      {error && <p className="notice notice-error" role="alert">{error} Gösterilen bilgiler güncel olmayabilir.</p>}

      <div className="stat-grid">
        <OccupancyCard summary={summary} />
        <StatCard icon={ReceiptText} label="Bugünkü hesap" value={formatMoney(summary.todayBilled)}>
          Biten kiralamaların toplamı
        </StatCard>
        <StatCard icon={HandCoins} label="Bugünkü tahsilat" value={formatMoney(summary.todayCollected)}>
          Nakit {formatMoney(summary.todayCash)} · Kart {formatMoney(summary.todayCard)}
        </StatCard>
        <StatCard icon={NotebookPen} label="Bekleyen borç" value={formatMoney(summary.outstandingDebt)}>
          <Link to="/payments">Borçları görüntüle</Link>
        </StatCard>
      </div>

      {openRentals.length > 0 && (
        <section className="section">
          <header className="section-header"><h2>Aktif kiralamalar</h2><span className="count">{openRentals.length}</span></header>
          <div className="card card-flush"><RentalTable rentals={openRentals} /></div>
        </section>
      )}

      {salons.length === 0 && (
        <EmptyState title="Henüz salon yok" text="Bilgisayar ekleyebilmek için önce salon oluşturun.">
          <Link className="button button-primary" to="/salons">Salon oluştur</Link>
        </EmptyState>
      )}

      {salons.map((salon) => {
        const salonComputers = computers.filter((computer) => computer.salonId === salon.id)
        const busyCount = salonComputers.filter((computer) => computer.status !== 'Off').length
        return (
          <section key={salon.id} className="section">
            <header className="section-header">
              <h2>{salon.name}</h2>
              <span className="muted">
                {busyCount} / {salonComputers.length} dolu · localhost:{salon.port}
                {!salon.isHostRunning && ' · port kapalı'}
              </span>
            </header>
            {salonComputers.length === 0 ? (
              <EmptyState title="Bu salonda bilgisayar yok">
                <Link className="button" to="/computers">Bilgisayar ekle</Link>
              </EmptyState>
            ) : (
              <ComputerGrid salonId={salon.id} computers={salonComputers} workflow={workflow} onReordered={reload} />
            )}
          </section>
        )
      })}

      {workflow.dialogs}
    </>
  )
}
