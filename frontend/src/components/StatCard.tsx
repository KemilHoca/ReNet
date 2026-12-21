import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'

interface StatCardProps {
  icon: LucideIcon
  label: string
  value: string
  children?: ReactNode
}

/** Tek bir sayıyı öne çıkaran kart. children alt satırdaki kısa açıklamadır. */
export function StatCard({ icon: Icon, label, value, children }: StatCardProps) {
  return (
    <article className="card stat-card">
      <header>
        <span>{label}</span>
        <Icon size={18} aria-hidden="true" />
      </header>
      <strong className="stat-value">{value}</strong>
      <div className="stat-note">{children}</div>
    </article>
  )
}
