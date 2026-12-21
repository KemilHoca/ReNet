import { UsersRound } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { createCustomer, findDuplicateCustomers, updateCustomer } from '../api/customersApi'
import type { Customer, CustomerInput } from '../types'
import { formatDate } from '../utils/format'
import { Field } from './Field'
import { FormError } from './FormError'

interface CustomerFormProps {
  /** Verilirse düzenleme, verilmezse yeni kayıt */
  customer?: Customer
  /** Kaydedilen veya mükerrer uyarısında seçilen müşteri */
  onDone: (customer: Customer) => void
  onCancel: () => void
}

export function CustomerForm({ customer, onDone, onCancel }: CustomerFormProps) {
  const [firstName, setFirstName] = useState(customer?.firstName ?? '')
  const [lastName, setLastName] = useState(customer?.lastName ?? '')
  const [phone, setPhone] = useState(customer?.phone ?? '')
  const [duplicates, setDuplicates] = useState<Customer[]>([])
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function save(allowDuplicate: boolean) {
    const input: CustomerInput = { firstName: firstName.trim(), lastName: lastName.trim(), phone: phone.trim() || null }
    setIsSaving(true)
    setError('')

    try {
      if (customer) {
        onDone(await updateCustomer(customer.id, input))
        return
      }

      const matches = allowDuplicate ? [] : await findDuplicateCustomers(input)
      if (matches.length > 0) {
        setDuplicates(matches)
      } else {
        onDone(await createCustomer(input, allowDuplicate))
        return
      }
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    }
    setIsSaving(false)
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    save(false)
  }

  if (duplicates.length > 0) {
    return (
      <div className="form">
        <div className="notice notice-warning">
          <UsersRound size={18} />
          <span>Aynı ad, soyad ve telefonla kayıtlı müşteri var. Var olan kaydı kullanabilir veya yeni kayıt açabilirsiniz.</span>
        </div>
        <ul className="choice-list">
          {duplicates.map((duplicate) => (
            <li key={duplicate.id}>
              <div>
                <strong>{duplicate.firstName} {duplicate.lastName}</strong>
                <span className="muted">
                  {duplicate.phone ?? 'Telefon yok'} · {formatDate(duplicate.createdAt)} tarihinde eklendi
                </span>
              </div>
              <button type="button" className="button" onClick={() => onDone(duplicate)}>
                Bu müşteriyi kullan
              </button>
            </li>
          ))}
        </ul>
        <FormError message={error} />
        <footer className="modal-footer">
          <button type="button" className="button" onClick={() => setDuplicates([])}>Forma dön</button>
          <button type="button" className="button button-primary" disabled={isSaving} onClick={() => save(true)}>
            Yine de yeni kayıt aç
          </button>
        </footer>
      </div>
    )
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <div className="form-grid">
        <Field label="Ad">
          <input value={firstName} onChange={(event) => setFirstName(event.target.value)} required maxLength={60} autoFocus />
        </Field>
        <Field label="Soyad">
          <input value={lastName} onChange={(event) => setLastName(event.target.value)} required maxLength={60} />
        </Field>
        <Field label="Telefon (isteğe bağlı)" isWide>
          <input value={phone} onChange={(event) => setPhone(event.target.value)} type="tel" maxLength={20} placeholder="0500 000 00 00" />
        </Field>
      </div>
      <FormError message={error} />
      <footer className="modal-footer">
        <button type="button" className="button" onClick={onCancel}>Vazgeç</button>
        <button type="submit" className="button button-primary" disabled={isSaving}>
          {customer ? 'Değişiklikleri kaydet' : 'Müşteriyi kaydet'}
        </button>
      </footer>
    </form>
  )
}
