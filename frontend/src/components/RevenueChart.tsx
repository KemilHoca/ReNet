import { useState } from 'react'
import type { RevenueGroup } from '../api/reportsApi'
import type { RevenuePoint } from '../types'
import { formatMoney } from '../utils/format'

interface RevenueChartProps {
  points: RevenuePoint[]
  groupBy: RevenueGroup
}

const shortDate = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'short', timeZone: 'UTC' })
const monthName = new Intl.DateTimeFormat('tr-TR', { month: 'short', year: 'numeric', timeZone: 'UTC' })
const axisMoney = new Intl.NumberFormat('tr-TR', { notation: 'compact', maximumFractionDigits: 1 })

function formatPeriod(period: string, groupBy: RevenueGroup): string {
  const date = new Date(`${period}T00:00:00Z`)
  if (groupBy === 'monthly') return monthName.format(date)
  return groupBy === 'weekly' ? `${shortDate.format(date)} haftası` : shortDate.format(date)
}

/** Eksenin üst sınırını 1, 2, 5, 10, 20, 50... gibi yuvarlak bir sayıya çıkarır. */
function getAxisMax(highestValue: number): number {
  if (highestValue <= 0) return 1
  const power = 10 ** Math.floor(Math.log10(highestValue))
  const step = [1, 2, 5, 10].find((candidate) => candidate * power >= highestValue) ?? 10
  return step * power
}

/** Dönemlere göre toplam hesap ve tahsilat (yan yana sütunlar) */
export function RevenueChart({ points, groupBy }: RevenueChartProps) {
  const [activeIndex, setActiveIndex] = useState<number | null>(null)

  const highestValue = Math.max(...points.map((point) => Math.max(point.totalBilled, point.totalCollected)))
  const axisMax = getAxisMax(highestValue)
  const activePoint = activeIndex === null ? null : points[activeIndex]
  // En fazla yaklaşık 10 tarih etiketi gösterilir.
  const labelEvery = Math.ceil(points.length / 10)

  return (
    <figure className="chart">
      <figcaption>
        <span className="legend"><i className="legend-billed" /> Toplam hesap</span>
        <span className="legend"><i className="legend-collected" /> Tahsil edilen</span>
      </figcaption>
      <div className="chart-body">
        <div className="chart-axis" aria-hidden="true">
          {[1, 0.5, 0].map((ratio) => <span key={ratio}>{axisMoney.format(axisMax * ratio)} ₺</span>)}
        </div>
        <div className="chart-plot" onMouseLeave={() => setActiveIndex(null)}>
          {points.map((point, index) => (
            <button
              key={point.period} type="button" className="chart-column"
              aria-label={`${formatPeriod(point.period, groupBy)}: hesap ${formatMoney(point.totalBilled)}, tahsilat ${formatMoney(point.totalCollected)}`}
              onMouseEnter={() => setActiveIndex(index)} onFocus={() => setActiveIndex(index)} onBlur={() => setActiveIndex(null)}
            >
              <span className="chart-bars">
                <i className="bar-billed" style={{ height: `${(point.totalBilled / axisMax) * 100}%` }} />
                <i className="bar-collected" style={{ height: `${(point.totalCollected / axisMax) * 100}%` }} />
              </span>
              <span className="chart-label">{index % labelEvery === 0 ? formatPeriod(point.period, groupBy) : ''}</span>
            </button>
          ))}
          {activePoint && activeIndex !== null && (
            <div className="chart-tooltip" style={{ left: `${Math.min(Math.max(((activeIndex + 0.5) / points.length) * 100, 14), 86)}%` }}>
              <strong>{formatPeriod(activePoint.period, groupBy)}</strong>
              <span>Toplam hesap <b>{formatMoney(activePoint.totalBilled)}</b></span>
              <span>Tahsil edilen <b>{formatMoney(activePoint.totalCollected)}</b></span>
              <span>Nakit <b>{formatMoney(activePoint.cashCollected)}</b></span>
              <span>Kart <b>{formatMoney(activePoint.cardCollected)}</b></span>
            </div>
          )}
        </div>
      </div>
    </figure>
  )
}
