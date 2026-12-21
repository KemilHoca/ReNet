import type { ComputerActions } from './VirtualComputer'

interface SecurityScreenProps {
  actions: ComputerActions
  onClose: () => void
}

/** Ctrl + Alt + Del ekranının benzetimi. Gerçek kısayol yakalanmaz, düğmeyle açılır. */
export function SecurityScreen({ actions, onClose }: SecurityScreenProps) {
  return (
    <main className="security-screen">
      <nav aria-label="Güvenlik seçenekleri">
        <button type="button" onClick={actions.lock}>Kilitle</button>
        <button type="button" onClick={actions.restart}>Yeniden başlat</button>
        <button type="button" onClick={actions.shutdown}>Kapat ve hesabı al</button>
        <button type="button" className="sim-button" onClick={onClose} autoFocus>Geri dön</button>
      </nav>
    </main>
  )
}
