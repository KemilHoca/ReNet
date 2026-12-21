import { useState } from 'react'
import type { RentalWorkflow } from '../hooks/useRentalWorkflow'
import type { Computer, Rental } from '../types'
import { ControlPanel } from './ControlPanel'
import { DesktopIcons } from './DesktopIcons'
import { LockScreen } from './LockScreen'
import { SecurityScreen } from './SecurityScreen'
import { StartMenu } from './StartMenu'
import { SystemWindow } from './SystemWindow'
import { Taskbar } from './Taskbar'

interface VirtualComputerProps {
  computer: Computer
  rental: Rental
  workflow: RentalWorkflow
}

/** Bilgisayar ekranındaki işlemler. Kilit, süre ve ücret bilgisi her zaman Backend'den gelir. */
export interface ComputerActions {
  lock: () => void
  unlock: () => void
  restart: () => void
  togglePause: () => void
  shutdown: () => void
  openSecurity: () => void
}

/** Açık bilgisayar: masaüstü, kilit ekranı veya Ctrl+Alt+Del ekranı */
export function VirtualComputer({ computer, rental, workflow }: VirtualComputerProps) {
  const [isSecurityOpen, setIsSecurityOpen] = useState(false)
  const [isStartOpen, setIsStartOpen] = useState(false)
  const [isSystemOpen, setIsSystemOpen] = useState(false)

  function returnToDesktop() {
    setIsSecurityOpen(false)
    setIsStartOpen(false)
    setIsSystemOpen(false)
  }

  const actions: ComputerActions = {
    lock: () => {
      returnToDesktop()
      workflow.run(rental, 'lock', 'Ekran kilitlendi, süre devam ediyor.')
    },
    unlock: () => workflow.run(rental, 'unlock', 'Kilit açıldı.'),
    restart: () => {
      returnToDesktop()
      workflow.run(rental, 'restart', 'Bilgisayar yeniden başlatıldı, süre devam ediyor.')
    },
    togglePause: () =>
      rental.status === 'Paused'
        ? workflow.run(rental, 'resume', 'Süre kaldığı yerden devam ediyor.')
        : workflow.run(rental, 'pause', 'Süre duraklatıldı.'),
    shutdown: () => {
      returnToDesktop()
      workflow.end(rental)
    },
    openSecurity: () => {
      setIsStartOpen(false)
      setIsSecurityOpen(true)
    },
  }

  if (rental.isLocked) return <LockScreen customerName={rental.customerName} onUnlock={actions.unlock} />
  if (isSecurityOpen) return <SecurityScreen actions={actions} onClose={() => setIsSecurityOpen(false)} />

  return (
    <main className="desktop">
      <DesktopIcons onOpenSystem={() => setIsSystemOpen(true)} />
      <ControlPanel computer={computer} rental={rental} actions={actions} />
      {isSystemOpen && <SystemWindow computer={computer} onClose={() => setIsSystemOpen(false)} />}
      {isStartOpen && <StartMenu customerName={rental.customerName} actions={actions} onClose={() => setIsStartOpen(false)} />}
      <Taskbar computerName={computer.name} isStartOpen={isStartOpen} onToggleStart={() => setIsStartOpen(!isStartOpen)} />
    </main>
  )
}
