import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { updateComputerPrices } from '../api/computersApi'
import type { Computer } from '../types'
import { Field } from './Field'
import { FormError } from './FormError'
import { Modal } from './Modal'

interface PriceModalProps {
  computers: Computer[]
  onSaved: () => void
  onClose: () => void
}

/** Bir veya daha fazla bilgisayarın saatlik ücretini değiştirir. */
export function PriceModal({ computers, onSaved, onClose }: PriceModalProps) {
  const [hourlyRate, setHourlyRate] = useState(String(computers[0].hourlyRate))
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSaving(true)
    setError('')
    try {
      const computerIds = computers.map((computer) => computer.id)
      await updateComputerPrices(computerIds, Number(hourlyRate))
      onSaved()
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  const names = computers.map((computer) => computer.name).join(', ')

  return (
    <Modal title="Saatlik ücreti güncelle" description={names} size="small" onClose={onClose}>
      <form className="form" onSubmit={handleSubmit}>
        <Field label="Yeni saatlik ücret (TL)" hint="Süren kiralamalar başladıkları ücretle devam eder.">
          <input type="number" min="0.01" max="100000" step="0.01" required autoFocus value={hourlyRate} onChange={(event) => setHourlyRate(event.target.value)} />
        </Field>
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={onClose}>Vazgeç</button>
          <button type="submit" className="button button-primary" disabled={isSaving}>
            {computers.length} bilgisayarı güncelle
          </button>
        </footer>
      </form>
    </Modal>
  )
}
