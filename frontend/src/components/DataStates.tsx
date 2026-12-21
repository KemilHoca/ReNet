import { Inbox, LoaderCircle, TriangleAlert } from 'lucide-react'
import type { ReactNode } from 'react'

export function LoadingState({ text = 'Yükleniyor…' }: { text?: string }) {
  return (
    <div className="data-state" role="status">
      <LoaderCircle className="spin" size={26} />
      <p>{text}</p>
    </div>
  )
}

export function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  return (
    <div className="data-state data-state-error" role="alert">
      <TriangleAlert size={26} />
      <p>{message}</p>
      <button type="button" className="button" onClick={onRetry}>
        Tekrar dene
      </button>
    </div>
  )
}

interface EmptyStateProps {
  title: string
  text?: string
  children?: ReactNode
}

export function EmptyState({ title, text, children }: EmptyStateProps) {
  return (
    <div className="data-state">
      <Inbox size={26} />
      <strong>{title}</strong>
      {text && <p>{text}</p>}
      {children}
    </div>
  )
}
