import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { createComputer, updateComputer } from '../api/computersApi'
import type { Computer, ComputerInput, Salon } from '../types'
import { Field } from './Field'
import { FormError } from './FormError'

interface ComputerFormProps {
  computer?: Computer
  salons: Salon[]
  defaultHourlyRate: number
  onSaved: (computer: Computer) => void
  onCancel: () => void
}

function createInitialInput(computer: Computer | undefined, salons: Salon[], defaultHourlyRate: number): ComputerInput {
  if (computer) {
    const { salonId, name, processor, ram, gpu, storage, location, hourlyRate } = computer
    return { salonId, name, processor, ram, gpu, storage, location, hourlyRate }
  }

  return {
    salonId: salons[0].id, name: '', processor: '', ram: '', gpu: '', storage: '', location: '', hourlyRate: defaultHourlyRate,
  }
}

export function ComputerForm({ computer, salons, defaultHourlyRate, onSaved, onCancel }: ComputerFormProps) {
  const [input, setInput] = useState(() => createInitialInput(computer, salons, defaultHourlyRate))
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  const selectedSalon = salons.find((salon) => salon.id === input.salonId)
  const urlPreview = computer ? computer.simulationUrl : `${selectedSalon?.address}/computer/{otomatik numara}`

  function change(field: keyof ComputerInput, value: string | number) {
    setInput({ ...input, [field]: value })
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSaving(true)
    setError('')
    try {
      onSaved(computer ? await updateComputer(computer.id, input) : await createComputer(input))
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSaving(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="form-grid">
        <Field label="Bilgisayar adı">
          <input value={input.name} onChange={(event) => change('name', event.target.value)} required maxLength={80} autoFocus />
        </Field>
        <Field label="Salon" hint={computer ? 'Salon değiştirmek için "Taşı" işlemini kullanın.' : undefined}>
          <select value={input.salonId} onChange={(event) => change('salonId', Number(event.target.value))} disabled={!!computer}>
            {salons.map((salon) => <option key={salon.id} value={salon.id}>{salon.name}</option>)}
          </select>
        </Field>
        <Field label="İşlemci">
          <input value={input.processor} onChange={(event) => change('processor', event.target.value)} maxLength={100} />
        </Field>
        <Field label="Ekran kartı">
          <input value={input.gpu} onChange={(event) => change('gpu', event.target.value)} maxLength={100} />
        </Field>
        <Field label="RAM">
          <input value={input.ram} onChange={(event) => change('ram', event.target.value)} maxLength={100} placeholder="16 GB DDR5" />
        </Field>
        <Field label="Depolama">
          <input value={input.storage} onChange={(event) => change('storage', event.target.value)} maxLength={100} placeholder="1 TB NVMe" />
        </Field>
        <Field label="Konum / sıra">
          <input value={input.location} onChange={(event) => change('location', event.target.value)} maxLength={100} />
        </Field>
        <Field label="Saatlik ücret (TL)">
          <input
            type="number" min="0.01" max="100000" step="0.01" required
            value={input.hourlyRate || ''} onChange={(event) => change('hourlyRate', Number(event.target.value))}
          />
        </Field>
        <Field label="Simülasyon adresi" hint="Salonun adresinden otomatik oluşturulur." isWide>
          <output className="readonly-value">{urlPreview}</output>
        </Field>
      </div>
      <FormError message={error} />
      <footer className="modal-footer">
        <button type="button" className="button" onClick={onCancel}>Vazgeç</button>
        <button type="submit" className="button button-primary" disabled={isSaving}>
          {computer ? 'Değişiklikleri kaydet' : 'Bilgisayarı ekle'}
        </button>
      </footer>
    </form>
  )
}
