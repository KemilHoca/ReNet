import type { ReactNode } from 'react'

interface AppHeaderProps {
  title: string
  description?: string
  children?: ReactNode
}

/** Her sayfanın üst başlığı. children sağdaki işlem düğmeleridir. */
export function AppHeader({ title, description, children }: AppHeaderProps) {
  return (
    <header className="page-header">
      <div>
        <h1>{title}</h1>
        {description && <p className="muted">{description}</p>}
      </div>
      {children && <div className="page-actions">{children}</div>}
    </header>
  )
}
