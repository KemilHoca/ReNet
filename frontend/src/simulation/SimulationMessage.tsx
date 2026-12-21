import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { Logo } from '../components/Logo'

interface SimulationMessageProps {
  icon: LucideIcon
  title: string
  text: string
  children?: ReactNode
}

/** Karartılmış ekranda tek bir mesaj: bilgisayar kapalı, hata, giriş gerekli... */
export function SimulationMessage({ icon: Icon, title, text, children }: SimulationMessageProps) {
  return (
    <main className="sim-message">
      <Logo />
      <Icon size={44} strokeWidth={1.5} aria-hidden="true" />
      <h1>{title}</h1>
      <p>{text}</p>
      {children && <div className="sim-message-actions">{children}</div>}
    </main>
  )
}
