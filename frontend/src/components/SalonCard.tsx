import { Pencil, Plug, Trash2 } from 'lucide-react'
import type { Salon } from '../types'
import { StatusBadge } from './StatusBadge'

interface SalonCardProps {
  salon: Salon
  onEdit: () => void
  onDelete: () => void
  onStartHost: () => void
}

export function SalonCard({ salon, onEdit, onDelete, onStartHost }: SalonCardProps) {
  return (
    <article className="card salon-card">
      <header>
        <div>
          <h2>{salon.name}</h2>
          <span className="muted">{salon.salonType}</span>
        </div>
        <StatusBadge tone={salon.isHostRunning ? 'success' : 'danger'} label={salon.isHostRunning ? 'Port açık' : 'Port kapalı'} />
      </header>
      <p>{salon.description || 'Açıklama girilmedi.'}</p>
      <dl>
        <div>
          <dt>Adres</dt>
          <dd>
            {salon.isHostRunning ? <a href={salon.address} target="_blank" rel="noreferrer">{salon.address}</a> : salon.address}
          </dd>
        </div>
        <div>
          <dt>Bilgisayar</dt>
          <dd className="numeric">{salon.computerCount}</dd>
        </div>
      </dl>
      <footer>
        {!salon.isHostRunning && (
          <button type="button" className="button button-primary" onClick={onStartHost}><Plug size={16} /> Portu aç</button>
        )}
        <button type="button" className="button" onClick={onEdit}><Pencil size={16} /> Düzenle</button>
        <button type="button" className="button button-quiet-danger" onClick={onDelete}><Trash2 size={16} /> Sil</button>
      </footer>
    </article>
  )
}
