import { X } from 'lucide-react'
import { useEffect, useRef, type ReactNode } from 'react'

interface ModalProps {
  title: string
  description?: string
  size?: 'small' | 'medium' | 'large'
  onClose: () => void
  children: ReactNode
}

/** Bütün pencerelerin ortak çerçevesi. Odak yönetimini ve Esc tuşunu tarayıcının <dialog> öğesi sağlar. */
export function Modal({ title, description, size = 'medium', onClose, children }: ModalProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const dialog = dialogRef.current
    dialog?.showModal()
    return () => dialog?.close()
  }, [])

  return (
    <dialog
      ref={dialogRef}
      className={`modal modal-${size}`}
      aria-label={title}
      onCancel={(event) => {
        event.preventDefault()
        onClose()
      }}
    >
      <header className="modal-header">
        <div>
          <h2>{title}</h2>
          {description && <p className="muted">{description}</p>}
        </div>
        <button type="button" className="icon-button" onClick={onClose} aria-label="Pencereyi kapat">
          <X size={18} />
        </button>
      </header>
      {children}
    </dialog>
  )
}
