import type { ReactNode } from 'react'

interface FieldProps {
  label: string
  hint?: string
  isWide?: boolean
  children: ReactNode
}

/** Etiket + giriş alanı + isteğe bağlı açıklama */
export function Field({ label, hint, isWide, children }: FieldProps) {
  return (
    <label className={isWide ? 'field field-wide' : 'field'}>
      <span className="field-label">{label}</span>
      {children}
      {hint && <span className="field-hint">{hint}</span>}
    </label>
  )
}
