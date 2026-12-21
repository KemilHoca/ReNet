import { CircleAlert } from 'lucide-react'

/** Form ve pencerelerin içindeki hata kutusu. Mesaj boşsa hiçbir şey göstermez. */
export function FormError({ message }: { message: string }) {
  if (!message) return null

  return (
    <div className="notice notice-error" role="alert">
      <CircleAlert size={18} />
      <span>{message}</span>
    </div>
  )
}
