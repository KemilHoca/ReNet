import { CircleUserRound, LockOpen } from 'lucide-react'
import { useNow } from '../hooks/useNow'
import { formatClock, formatLongDate } from '../utils/format'

/** Temsili kilit ekranı. Süre ve ücret arka planda işlemeye devam eder. */
export function LockScreen({ customerName, onUnlock }: { customerName: string; onUnlock: () => void }) {
  const now = useNow()

  return (
    <main className="lock-screen">
      <time>
        <strong>{formatClock(now)}</strong>
        <span>{formatLongDate(now)}</span>
      </time>
      <section>
        <CircleUserRound size={64} strokeWidth={1.2} aria-hidden="true" />
        <h1>{customerName}</h1>
        <p>Bilgisayar kilitli. Kullanım süresi devam ediyor.</p>
        <button type="button" className="sim-button" onClick={onUnlock}><LockOpen size={17} /> Yönetici olarak kilidi aç</button>
      </section>
    </main>
  )
}
