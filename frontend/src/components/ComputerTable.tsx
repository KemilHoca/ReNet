import { ArrowRightLeft, BadgeTurkishLira, Pencil, Trash2 } from 'lucide-react'
import type { Computer } from '../types'
import { formatMoney } from '../utils/format'
import { ActionMenu } from './ActionMenu'
import { ComputerStatusBadge } from './RentalBadges'
import { SimulationLink } from './SimulationLink'

interface ComputerTableProps {
  computers: Computer[]
  selectedIds: number[]
  onSelectionChange: (ids: number[]) => void
  onEdit: (computer: Computer) => void
  onPrice: (computer: Computer) => void
  onMove: (computer: Computer) => void
  onDelete: (computer: Computer) => void
}

export function ComputerTable(props: ComputerTableProps) {
  const { computers, selectedIds, onSelectionChange } = props
  const areAllSelected = computers.every((computer) => selectedIds.includes(computer.id))

  function toggleAll() {
    onSelectionChange(areAllSelected ? [] : computers.map((computer) => computer.id))
  }

  function toggleOne(id: number) {
    const isSelected = selectedIds.includes(id)
    onSelectionChange(isSelected ? selectedIds.filter((item) => item !== id) : [...selectedIds, id])
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th className="cell-check">
              <input type="checkbox" aria-label="Tümünü seç" checked={areAllSelected} onChange={toggleAll} />
            </th>
            <th>Bilgisayar</th>
            <th>Salon</th>
            <th>Donanım</th>
            <th className="align-right">Saatlik ücret</th>
            <th>Durum</th>
            <th><span className="visually-hidden">İşlemler</span></th>
          </tr>
        </thead>
        <tbody>
          {computers.map((computer) => (
            <tr key={computer.id}>
              <td className="cell-check">
                <input
                  type="checkbox" aria-label={`${computer.name} seç`}
                  checked={selectedIds.includes(computer.id)} onChange={() => toggleOne(computer.id)}
                />
              </td>
              <td>
                <strong>{computer.name}</strong>
                <span className="cell-note">{computer.location || 'Konum girilmedi'}</span>
              </td>
              <td>{computer.salonName}</td>
              <td>
                {[computer.processor, computer.gpu].filter(Boolean).join(' · ') || '—'}
                <span className="cell-note">{[computer.ram, computer.storage].filter(Boolean).join(' · ')}</span>
              </td>
              <td className="align-right numeric">{formatMoney(computer.hourlyRate)}</td>
              <td><ComputerStatusBadge computer={computer} /></td>
              <td className="cell-actions">
                <SimulationLink computer={computer} />
                <ActionMenu
                  label={`${computer.name} işlemleri`}
                  items={[
                    { label: 'Düzenle', icon: Pencil, onSelect: () => props.onEdit(computer) },
                    { label: 'Ücreti değiştir', icon: BadgeTurkishLira, onSelect: () => props.onPrice(computer) },
                    { label: 'Başka salona taşı', icon: ArrowRightLeft, onSelect: () => props.onMove(computer) },
                    { label: 'Sil', icon: Trash2, isDangerous: true, onSelect: () => props.onDelete(computer) },
                  ]}
                />
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
