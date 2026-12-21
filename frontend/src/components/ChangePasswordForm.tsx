import { useState, type FormEvent } from 'react'
import { changePassword } from '../api/authApi'
import { getErrorMessage } from '../api/client'
import type { CurrentUser } from '../types'
import { Field } from './Field'
import { FormError } from './FormError'

export function ChangePasswordForm({ onChanged }: { onChanged: (user: CurrentUser) => void }) {
  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [newPasswordRepeat, setNewPasswordRepeat] = useState('')
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    if (newPassword !== newPasswordRepeat) {
      setError('Yeni şifre ile tekrarı aynı değil.')
      return
    }

    setIsSaving(true)
    setError('')
    try {
      const user = await changePassword(currentPassword, newPassword, newPasswordRepeat)
      setCurrentPassword('')
      setNewPassword('')
      setNewPasswordRepeat('')
      onChanged(user)
    } catch (requestError) {
      setError(getErrorMessage(requestError))
    }
    setIsSaving(false)
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <Field label="Mevcut şifre">
        <input type="password" autoComplete="current-password" required value={currentPassword} onChange={(event) => setCurrentPassword(event.target.value)} />
      </Field>
      <Field label="Yeni şifre" hint="En az 8 karakter">
        <input type="password" autoComplete="new-password" required minLength={8} maxLength={100} value={newPassword} onChange={(event) => setNewPassword(event.target.value)} />
      </Field>
      <Field label="Yeni şifre (tekrar)">
        <input type="password" autoComplete="new-password" required value={newPasswordRepeat} onChange={(event) => setNewPasswordRepeat(event.target.value)} />
      </Field>
      <FormError message={error} />
      <button type="submit" className="button button-primary" disabled={isSaving}>Şifreyi değiştir</button>
    </form>
  )
}
