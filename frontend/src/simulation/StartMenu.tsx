import { CircleUserRound, FileText, Folder, Gamepad2, Globe, Lock, Music, Power, RotateCw, Settings } from 'lucide-react'
import type { ComputerActions } from './VirtualComputer'

const apps = [
  { label: 'Tarayıcı', icon: Globe },
  { label: 'Oyunlar', icon: Gamepad2 },
  { label: 'Belgeler', icon: Folder },
  { label: 'Müzik', icon: Music },
  { label: 'Notlar', icon: FileText },
  { label: 'Ayarlar', icon: Settings },
]

interface StartMenuProps {
  customerName: string
  actions: ComputerActions
  onClose: () => void
}

export function StartMenu({ customerName, actions, onClose }: StartMenuProps) {
  return (
    <>
      <div className="start-backdrop" onClick={onClose} />
      <section className="start-menu" aria-label="Başlat menüsü">
        <h2>Sabitlenenler</h2>
        <div className="start-apps">
          {apps.map((app) => (
            <span key={app.label}><app.icon size={26} strokeWidth={1.6} />{app.label}</span>
          ))}
        </div>
        <footer>
          <span><CircleUserRound size={22} /> {customerName}</span>
          <div>
            <button type="button" onClick={actions.lock} aria-label="Kilitle" title="Kilitle"><Lock size={18} /></button>
            <button type="button" onClick={actions.restart} aria-label="Yeniden başlat" title="Yeniden başlat"><RotateCw size={18} /></button>
            <button type="button" onClick={actions.shutdown} aria-label="Kapat" title="Kapat"><Power size={18} /></button>
          </div>
        </footer>
      </section>
    </>
  )
}
