import { Lock, Pause, Play, Power, RotateCw, ShieldEllipsis } from 'lucide-react'
import { RentalTimer } from '../components/RentalTimer'
import type { Computer, Rental } from '../types'
import { formatMoney } from '../utils/format'
import type { ComputerActions } from './VirtualComputer'

interface ControlPanelProps {
  computer: Computer
  rental: Rental
  actions: ComputerActions
}

/** Masaüstündeki oturum bilgisi ve yönetici kontrolleri */
export function ControlPanel({ computer, rental, actions }: ControlPanelProps) {
  const isPaused = rental.status === 'Paused'

  return (
    <aside className="control-panel" aria-label="Oturum bilgisi">
      <header>
        <strong>{computer.name}</strong>
        <span>{rental.customerName}</span>
      </header>
      <div className="control-time">
        <strong><RentalTimer rental={rental} /></strong>
        <span>{isPaused ? 'Süre duraklatıldı' : 'Kullanım süresi'}</span>
      </div>
      <div className="control-fee">
        <strong className="numeric">{formatMoney(rental.liveAmount)}</strong>
        <span>Anlık ücret, dakikada bir güncellenir · {formatMoney(rental.hourlyRate)}/sa</span>
      </div>
      <div className="control-buttons">
        <button type="button" onClick={actions.togglePause}>
          {isPaused ? <Play size={17} /> : <Pause size={17} />} {isPaused ? 'Devam ettir' : 'Duraklat'}
        </button>
        <button type="button" onClick={actions.lock}><Lock size={17} /> Kilitle</button>
        <button type="button" onClick={actions.restart}><RotateCw size={17} /> Yeniden başlat</button>
        <button type="button" onClick={actions.openSecurity}><ShieldEllipsis size={17} /> Ctrl+Alt+Del</button>
        <button type="button" className="control-shutdown" onClick={actions.shutdown}><Power size={17} /> Kapat ve hesabı al</button>
      </div>
    </aside>
  )
}
