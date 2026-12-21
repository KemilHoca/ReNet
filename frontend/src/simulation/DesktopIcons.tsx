import { FileText, Folder, Gamepad2, Globe, Monitor, Music, Trash2 } from 'lucide-react'

const decorativeIcons = [
  { label: 'Geri Dönüşüm', icon: Trash2, color: '#e2e8f0' },
  { label: 'Belgeler', icon: Folder, color: '#fcd34d' },
  { label: 'Web Tarayıcı', icon: Globe, color: '#7dd3fc' },
  { label: 'Oyunlar', icon: Gamepad2, color: '#c4b5fd' },
  { label: 'Müzik', icon: Music, color: '#fda4af' },
  { label: 'Notlar', icon: FileText, color: '#bbf7d0' },
]

/** "Bu Bilgisayar" donanım bilgisini açar; diğer simgeler yalnızca temsilidir. */
export function DesktopIcons({ onOpenSystem }: { onOpenSystem: () => void }) {
  return (
    <div className="desktop-icons">
      <button type="button" className="desktop-icon" onClick={onOpenSystem}>
        <Monitor size={34} strokeWidth={1.5} color="#bfdbfe" />
        Bu Bilgisayar
      </button>
      {decorativeIcons.map((item) => (
        <span key={item.label} className="desktop-icon">
          <item.icon size={34} strokeWidth={1.5} color={item.color} />
          {item.label}
        </span>
      ))}
    </div>
  )
}
