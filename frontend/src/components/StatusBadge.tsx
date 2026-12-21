type BadgeTone = 'primary' | 'warning' | 'neutral' | 'success' | 'danger'

interface StatusBadgeProps {
  tone: BadgeTone
  label: string
}

export function StatusBadge({ tone, label }: StatusBadgeProps) {
  return (
    <span className={`badge badge-${tone}`}>
      <span className="badge-dot" aria-hidden="true" />
      {label}
    </span>
  )
}
