import { Ban, Lock, LockOpen, Monitor, MonitorPause, Pause, Play, RotateCw, Square, Wallet } from 'lucide-react'
import type { ReactNode } from 'react'
import type { RentalWorkflow } from '../hooks/useRentalWorkflow'
import type { Computer, Rental } from '../types'
import { formatMoney } from '../utils/format'
import { getHardwareSummary } from '../utils/labels'
import { ActionMenu, type MenuItem } from './ActionMenu'
import { ComputerStatusBadge } from './RentalBadges'
import { RentalTimer } from './RentalTimer'
import { SimulationLink } from './SimulationLink'

interface ComputerCardProps {
  computer: Computer
  workflow: RentalWorkflow
  /** Sıralama tutamacı (ComputerGrid sağlar) */
  dragHandle: ReactNode
}

export function ComputerCard({ computer, workflow, dragHandle }: ComputerCardProps) {
  const rental = computer.openRental
  const ScreenIcon = computer.status === 'Paused' ? MonitorPause : Monitor

  return (
    <article className={`card computer-card computer-${computer.status.toLowerCase()}`}>
      <header>
        <span className="computer-icon"><ScreenIcon size={20} aria-hidden="true" /></span>
        <div className="computer-title">
          <h3>{computer.name}</h3>
          <span className="muted">{[computer.salonName, computer.location].filter(Boolean).join(' · ')}</span>
        </div>
        {dragHandle}
      </header>

      <p className="computer-hardware">{getHardwareSummary(computer) || 'Donanım bilgisi girilmedi'}</p>

      <div className="computer-status-row">
        <ComputerStatusBadge computer={computer} />
        {rental?.isLocked && <span className="tag"><Lock size={12} /> Kilitli</span>}
        <span className="computer-rate numeric">{formatMoney(computer.hourlyRate)}/sa</span>
      </div>

      {rental ? <RentalSummary rental={rental} /> : <div className="rental-summary is-empty">Kiralamaya hazır</div>}

      <footer>
        {rental ? (
          <RentalButtons rental={rental} workflow={workflow} />
        ) : (
          <button type="button" className="button button-primary grow" onClick={() => workflow.start(computer)}>
            <Play size={16} /> Kiralama başlat
          </button>
        )}
        <SimulationLink computer={computer} />
        {rental && rental.status !== 'AwaitingPayment' && (
          <ActionMenu label={`${computer.name} işlemleri`} items={createMenuItems(rental, workflow)} />
        )}
      </footer>
    </article>
  )
}

function RentalSummary({ rental }: { rental: Rental }) {
  const isEnded = rental.status === 'AwaitingPayment'
  const amount = isEnded ? (rental.totalAmount ?? 0) : rental.liveAmount

  return (
    <div className="rental-summary">
      <span className="rental-customer">{rental.customerName}</span>
      <div className="rental-figures">
        <strong><RentalTimer rental={rental} /></strong>
        <strong className="numeric" title={isEnded ? 'Kesin tutar' : 'Anlık ücret dakikada bir güncellenir'}>
          {formatMoney(amount)}
        </strong>
      </div>
    </div>
  )
}

function RentalButtons({ rental, workflow }: { rental: Rental; workflow: RentalWorkflow }) {
  if (rental.status === 'AwaitingPayment') {
    return (
      <button type="button" className="button button-primary grow" onClick={() => workflow.pay(rental)}>
        <Wallet size={16} /> Tahsilatı tamamla
      </button>
    )
  }

  const isPaused = rental.status === 'Paused'
  return (
    <>
      <button type="button" className="button grow" onClick={() => workflow.end(rental)}>
        <Square size={15} /> Sonlandır
      </button>
      <button
        type="button"
        className="icon-button"
        aria-label={isPaused ? 'Süreyi devam ettir' : 'Süreyi duraklat'}
        title={isPaused ? 'Süreyi devam ettir' : 'Süreyi duraklat'}
        onClick={() =>
          isPaused
            ? workflow.run(rental, 'resume', 'Süre kaldığı yerden devam ediyor.')
            : workflow.run(rental, 'pause', 'Süre duraklatıldı.')
        }
      >
        {isPaused ? <Play size={17} /> : <Pause size={17} />}
      </button>
    </>
  )
}

function createMenuItems(rental: Rental, workflow: RentalWorkflow): MenuItem[] {
  const lockItem: MenuItem = rental.isLocked
    ? { label: 'Kilidi aç', icon: LockOpen, onSelect: () => workflow.run(rental, 'unlock', 'Ekran kilidi açıldı.') }
    : { label: 'Ekranı kilitle', icon: Lock, onSelect: () => workflow.run(rental, 'lock', 'Ekran kilitlendi, süre devam ediyor.') }

  return [
    lockItem,
    { label: 'Yeniden başlat', icon: RotateCw, onSelect: () => workflow.run(rental, 'restart', 'Bilgisayar yeniden başlatıldı.') },
    { label: 'Kiralamayı iptal et', icon: Ban, isDangerous: true, onSelect: () => workflow.cancel(rental) },
  ]
}
