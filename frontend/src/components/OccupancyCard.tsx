import { Monitor } from 'lucide-react'
import type { DashboardSummary, SalonDistribution } from '../types'

/** Toplam bilgisayar sayısı, durum dağılımı ve salonlara göre doluluk */
export function OccupancyCard({ summary }: { summary: DashboardSummary }) {
  return (
    <article className="card occupancy-card">
      <header>
        <span>Bilgisayarlar</span>
        <Monitor size={18} aria-hidden="true" />
      </header>
      <div className="occupancy-counts">
        <Count label="Toplam" value={summary.totalComputers} />
        <Count label="Kullanımda" value={summary.inUseComputers} tone="inuse" />
        <Count label="Duraklatıldı" value={summary.pausedComputers} tone="paused" />
        <Count label="Kapalı" value={summary.offComputers} tone="off" />
      </div>
      <ul className="occupancy-salons">
        {summary.salons.map((salon) => <SalonRow key={salon.salonId} salon={salon} />)}
      </ul>
    </article>
  )
}

function Count({ label, value, tone }: { label: string; value: number; tone?: string }) {
  return (
    <div>
      <strong className="numeric">{value}</strong>
      <span>{tone && <i className={`seat seat-${tone}`} aria-hidden="true" />}{label}</span>
    </div>
  )
}

/** Her bilgisayar bir kutu olarak gösterilir: önce kullanılanlar, sonra duraklatılanlar, sonra kapalılar */
function SalonRow({ salon }: { salon: SalonDistribution }) {
  const seats = [
    ...Array(salon.inUseComputers).fill('inuse'),
    ...Array(salon.pausedComputers).fill('paused'),
    ...Array(salon.offComputers).fill('off'),
  ]

  return (
    <li>
      <span>{salon.salonName}</span>
      <span className="seats" aria-hidden="true">
        {seats.map((state, index) => <i key={index} className={`seat seat-${state}`} />)}
      </span>
      <span className="numeric muted">{salon.inUseComputers + salon.pausedComputers} / {salon.totalComputers}</span>
    </li>
  )
}
