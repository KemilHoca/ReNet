import { CircleAlert, CircleCheck } from 'lucide-react'
import { createContext, useCallback, useContext, useState, type ReactNode } from 'react'

type ToastType = 'success' | 'error'

interface Toast {
  id: number
  type: ToastType
  message: string
}

type ShowToast = (type: ToastType, message: string) => void

const ToastContext = createContext<ShowToast | null>(null)

const VISIBLE_MS = 4500
let nextToastId = 1

/** Sağ alttaki kısa süreli bildirimleri gösterir. */
export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])

  const showToast = useCallback<ShowToast>((type, message) => {
    const id = nextToastId++
    setToasts((current) => [...current, { id, type, message }])
    setTimeout(() => {
      setToasts((current) => current.filter((toast) => toast.id !== id))
    }, VISIBLE_MS)
  }, [])

  return (
    <ToastContext.Provider value={showToast}>
      {children}
      <div className="toast-list" role="status" aria-live="polite">
        {toasts.map((toast) => (
          <div key={toast.id} className={`toast toast-${toast.type}`}>
            {toast.type === 'success' ? <CircleCheck size={18} /> : <CircleAlert size={18} />}
            {toast.message}
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  )
}

export function useToast(): ShowToast {
  const context = useContext(ToastContext)
  if (!context) throw new Error('useToast, ToastProvider içinde kullanılmalıdır.')
  return context
}
