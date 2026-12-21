import { Folder, Globe, LayoutGrid, Search, Volume2, Wifi } from 'lucide-react'
import { useNow } from '../hooks/useNow'
import { formatClock } from '../utils/format'

const taskbarDate = new Intl.DateTimeFormat('tr-TR', { timeZone: 'Europe/Istanbul' })

interface TaskbarProps {
  computerName: string
  isStartOpen: boolean
  onToggleStart: () => void
}

export function Taskbar({ computerName, isStartOpen, onToggleStart }: TaskbarProps) {
  const now = useNow()

  return (
    <footer className="taskbar">
      <span className="taskbar-name">{computerName}</span>
      <div className="taskbar-center">
        <button type="button" className="start-button" aria-label="Başlat" aria-expanded={isStartOpen} onClick={onToggleStart}>
          <LayoutGrid size={22} fill="currentColor" strokeWidth={1} />
        </button>
        <span aria-hidden="true"><Search size={20} /></span>
        <span aria-hidden="true"><Folder size={20} /></span>
        <span aria-hidden="true"><Globe size={20} /></span>
      </div>
      <div className="taskbar-tray">
        <Wifi size={16} aria-hidden="true" />
        <Volume2 size={16} aria-hidden="true" />
        <time className="numeric">{formatClock(now)}<br />{taskbarDate.format(now)}</time>
      </div>
    </footer>
  )
}
