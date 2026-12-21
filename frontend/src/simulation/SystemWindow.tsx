import { X } from 'lucide-react'
import type { Computer } from '../types'

export function SystemWindow({ computer, onClose }: { computer: Computer; onClose: () => void }) {
  const rows = [
    ['Bilgisayar adı', computer.name],
    ['Salon', computer.salonName],
    ['İşlemci', computer.processor],
    ['Ekran kartı', computer.gpu],
    ['RAM', computer.ram],
    ['Depolama', computer.storage],
  ]

  return (
    <section className="system-window" aria-label="Bu Bilgisayar">
      <header>
        Bu Bilgisayar
        <button type="button" onClick={onClose} aria-label="Kapat"><X size={16} /></button>
      </header>
      <dl>
        {rows.map(([label, value]) => (
          <div key={label}><dt>{label}</dt><dd>{value || '—'}</dd></div>
        ))}
      </dl>
    </section>
  )
}
