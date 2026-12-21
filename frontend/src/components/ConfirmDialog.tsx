import { useState } from 'react'
import { getErrorMessage } from '../api/client'
import { FormError } from './FormError'
import { Modal } from './Modal'

interface ConfirmDialogProps {
  title: string
  message: string
  confirmLabel: string
  isDangerous?: boolean
  onConfirm: () => Promise<void>
  onClose: () => void
}

/** Geri alınması zor işlemlerden önce onay ister. Başarılı olursa kapanır, hata olursa mesajı gösterir. */
export function ConfirmDialog(props: ConfirmDialogProps) {
  const [isBusy, setIsBusy] = useState(false)
  const [error, setError] = useState('')

  async function handleConfirm() {
    setIsBusy(true)
    setError('')
    try {
      await props.onConfirm()
      props.onClose()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsBusy(false)
    }
  }

  return (
    <Modal title={props.title} size="small" onClose={props.onClose}>
      <p className="modal-text">{props.message}</p>
      <FormError message={error} />
      <footer className="modal-footer">
        <button type="button" className="button" onClick={props.onClose}>
          Vazgeç
        </button>
        <button
          type="button"
          className={props.isDangerous ? 'button button-danger' : 'button button-primary'}
          onClick={handleConfirm}
          disabled={isBusy}
        >
          {props.confirmLabel}
        </button>
      </footer>
    </Modal>
  )
}
