import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { createSalon, updateSalon } from '../api/salonsApi'
import type { Salon } from '../types'
import { Field } from './Field'
import { FormError } from './FormError'

const suggestedTypes = ['Oyun Salonu', 'Çalışma Salonu', 'VIP Salonu']

interface SalonFormProps {
  salon?: Salon
  onSaved: (salon: Salon) => void
  onCancel: () => void
}

export function SalonForm({ salon, onSaved, onCancel }: SalonFormProps) {
  const [name, setName] = useState(salon?.name ?? '')
  const [salonType, setSalonType] = useState(salon?.salonType ?? '')
  const [address, setAddress] = useState(salon?.address ?? 'http://localhost:')
  const [description, setDescription] = useState(salon?.description ?? '')
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSaving(true)
    setError('')
    const input = { name, salonType, address, description }
    try {
      onSaved(salon ? await updateSalon(salon.id, input) : await createSalon(input))
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="form-grid">
        <Field label="Salon adı">
          <input value={name} onChange={(event) => setName(event.target.value)} required maxLength={80} autoFocus />
        </Field>
        <Field label="Salon türü" hint="Listeden seçin veya kendi türünüzü yazın.">
          <input value={salonType} onChange={(event) => setSalonType(event.target.value)} required maxLength={80} list="salon-types" />
          <datalist id="salon-types">
            {suggestedTypes.map((type) => <option key={type} value={type} />)}
          </datalist>
        </Field>
        <Field label="Localhost adresi" hint="Kaydedince bu port gerçekten açılır. Örnek: http://localhost:5204" isWide>
          <input value={address} onChange={(event) => setAddress(event.target.value)} required spellCheck={false} />
        </Field>
        <Field label="Açıklama" isWide>
          <textarea value={description} onChange={(event) => setDescription(event.target.value)} rows={3} maxLength={500} />
        </Field>
      </div>
      <FormError message={error} />
      <footer className="modal-footer">
        <button type="button" className="button" onClick={onCancel}>Vazgeç</button>
        <button type="submit" className="button button-primary" disabled={isSaving}>
          {salon ? 'Değişiklikleri kaydet' : 'Salonu oluştur'}
        </button>
      </footer>
    </form>
  )
}
