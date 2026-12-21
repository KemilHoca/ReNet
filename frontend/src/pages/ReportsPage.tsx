import { Banknote, CreditCard, HandCoins, NotebookPen, ReceiptText, Timer } from 'lucide-react'
import { useCallback, useState } from 'react'
import { getComputerUsage, getDebts, getReportSummary, getRevenue, type RevenueGroup } from '../api/reportsApi'
import { AppHeader } from '../components/AppHeader'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { createPresetRange, ReportFilters, type ReportRange } from '../components/ReportFilters'
import { RevenueChart } from '../components/RevenueChart'
import { StatCard } from '../components/StatCard'
import { UsageTable } from '../components/UsageTable'
import { useApiData } from '../hooks/useApiData'
import { formatDuration, formatMoney } from '../utils/format'

/** Uzun aralıklarda sütun sayısı okunabilir kalsın diye haftalara veya aylara geçilir. */
function chooseGroup(from: string, to: string): RevenueGroup {
  const days = (Date.parse(to) - Date.parse(from)) / 86_400_000 + 1
  if (days <= 31) return 'daily'
  return days <= 180 ? 'weekly' : 'monthly'
}

export function ReportsPage() {
  const [range, setRange] = useState<ReportRange>(() => createPresetRange('daily'))
  const { from, to } = range
  const groupBy = chooseGroup(from, to)

  const loadReport = useCallback(async () => {
    const [summary, revenue, usages, debts] = await Promise.all([
      getReportSummary(from, to), getRevenue(from, to, groupBy), getComputerUsage(from, to), getDebts(),
    ])
    return { summary, revenue, usages, debts }
  }, [from, to, groupBy])
  const { data, error, isLoading, reload } = useApiData(loadReport)

  return (
    <>
      <AppHeader title="Raporlar" description="Gelir ve bilgisayar kullanımı. Günler Türkiye saatine göredir." />
      <ReportFilters range={range} onChange={setRange} />

      {isLoading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={reload} />}

      {data && !error && (
        <>
          <div className="stat-grid stat-grid-even">
            <StatCard icon={ReceiptText} label="Toplam hesap" value={formatMoney(data.summary.totalBilled)}>
              {data.summary.rentalCount} tamamlanan kiralama
            </StatCard>
            <StatCard icon={HandCoins} label="Tahsil edilen" value={formatMoney(data.summary.totalCollected)}>
              Eski borç ödemeleri dahil
            </StatCard>
            <StatCard icon={NotebookPen} label="Bekleyen borç" value={formatMoney(data.summary.pendingDebt)}>
              Bu aralıkta biten kiralamalardan
            </StatCard>
            <StatCard icon={Banknote} label="Nakit tahsilat" value={formatMoney(data.summary.cashCollected)} />
            <StatCard icon={CreditCard} label="Kart tahsilatı" value={formatMoney(data.summary.cardCollected)} />
            <StatCard icon={Timer} label="Toplam kullanım" value={formatDuration(data.summary.totalSeconds)}>
              saat : dakika : saniye
            </StatCard>
          </div>

          {data.revenue.length > 1 && (
            <section className="section">
              <header className="section-header"><h2>Hesap ve tahsilat</h2></header>
              <div className="card"><RevenueChart points={data.revenue} groupBy={groupBy} /></div>
            </section>
          )}

          <section className="section">
            <header className="section-header"><h2>Bilgisayar kullanımı</h2></header>
            {data.usages.length === 0 ? <EmptyState title="Bilgisayar yok" /> : <div className="card card-flush"><UsageTable usages={data.usages} /></div>}
          </section>

          <section className="section">
            <header className="section-header"><h2>Açık borçlar</h2><span className="muted">Tarihten bağımsız, bugünkü durum</span></header>
            {data.debts.length === 0 ? (
              <EmptyState title="Açık borç yok" />
            ) : (
              <div className="card card-flush table-wrap">
                <table>
                  <thead><tr><th>Müşteri</th><th className="align-right">Borç sayısı</th><th className="align-right">Toplam borç</th></tr></thead>
                  <tbody>
                    {data.debts.map((debt) => (
                      <tr key={debt.customerId}>
                        <td><strong>{debt.customerName}</strong></td>
                        <td className="align-right numeric">{debt.rentals.length}</td>
                        <td className="align-right numeric">{formatMoney(debt.totalDebt)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </>
      )}
    </>
  )
}
