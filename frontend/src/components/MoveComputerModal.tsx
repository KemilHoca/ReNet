import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { moveComputer } from '../api/computersApi'
import type { Computer, Salon } from '../types'
import { Field } from './Field'
import { FormError } from './FormError'
import { Modal } from './Modal'

interface MoveComputerModalProps {
  computer: Computer
  salons: Salon[]
  onMoved: (computer: Computer) => void
  onClose: () => void
}

export function MoveComputerModal({ computer, salons, onMoved, onClose }: MoveComputerModalProps) {
  const targets = salons.filter((salon) => salon.id !== computer.salonId)
  const [targetId, setTargetId] = useState(targets[0]?.id ?? 0)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  const target = targets.find((salon) => salon.id === targetId)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSaving(true)
    setError('')
    try {
      onMoved(await moveComputer(computer.id, targetId))
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  return (
    <Modal title={`${computer.name} bilgisayarını taşı`} description={`Şu anki salon: ${computer.salonName}`} size="small" onClose={onClose}>
      <form className="form" onSubmit={handleSubmit}>
        {target ? (
          <Field label="Yeni salon" hint={`Yeni adres: ${target.address}/computer/${computer.id}`}>
            <select value={targetId} onChange={(event) => setTargetId(Number(event.target.value))}>
              {targets.map((salon) => <option key={salon.id} value={salon.id}>{salon.name}</option>)}
            </select>
          </Field>
        ) : (
          <p>Taşınabilecek başka salon yok.</p>
        )}
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={onClose}>Vazgeç</button>
          <button type="submit" className="button button-primary" disabled={!target || isSaving}>Taşı</button>
        </footer>
      </form>
    </Modal>
  )
}
