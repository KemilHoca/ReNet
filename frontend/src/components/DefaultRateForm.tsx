import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { updateSettings } from '../api/settingsApi'
import { useToast } from '../hooks/useToast'
import { Field } from './Field'
import { FormError } from './FormError'

export function DefaultRateForm({ initialRate }: { initialRate: number }) {
  const [rate, setRate] = useState(String(initialRate))
  const [error, setError] = useState('')
  const showToast = useToast()

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError('')
    try {
      await updateSettings({ defaultHourlyRate: Number(rate) })
      showToast('success', 'Varsayılan ücret kaydedildi.')
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <Field label="Varsayılan saatlik ücret (TL)" hint="Yeni bilgisayar eklerken önerilir. Var olan bilgisayarları değiştirmez.">
        <input type="number" min="0.01" max="100000" step="0.01" required value={rate} onChange={(event) => setRate(event.target.value)} />
      </Field>
      <FormError message={error} />
      <button type="submit" className="button button-primary">Ücreti kaydet</button>
    </form>
  )
}
