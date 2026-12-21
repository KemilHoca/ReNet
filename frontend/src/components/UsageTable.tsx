import type { ComputerUsage } from '../types'
import { formatDuration, formatMoney } from '../utils/format'
import { ArchivedTag } from './RentalBadges'

/** Bilgisayar bazında kullanım. Çubuk, toplam kullanım süresi içindeki payı gösterir. */
export function UsageTable({ usages }: { usages: ComputerUsage[] }) {
  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Bilgisayar</th>
            <th className="usage-column">Kullanım payı</th>
            <th className="align-right">Süre</th>
            <th className="align-right">Kiralama</th>
            <th className="align-right">Toplam hesap</th>
          </tr>
        </thead>
        <tbody>
          {usages.map((usage) => (
            <tr key={usage.computerId}>
              <td>
                <strong>{usage.computerName}</strong> <ArchivedTag isArchived={usage.isArchived} />
                <span className="cell-note">{usage.salonName}</span>
              </td>
              <td>
                <div className="usage-bar">
                  <span><i style={{ width: `${usage.usagePercent}%` }} /></span>
                  <span className="numeric">%{usage.usagePercent.toLocaleString('tr-TR')}</span>
                </div>
              </td>
              <td className="align-right numeric">{formatDuration(usage.totalSeconds)}</td>
              <td className="align-right numeric">{usage.rentalCount}</td>
              <td className="align-right numeric">{formatMoney(usage.totalBilled)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
