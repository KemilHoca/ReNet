import { MonitorPlay } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { login } from '../api/authApi'
import { getErrorMessage } from '../api/client'
import { ChangePasswordForm } from '../components/ChangePasswordForm'
import { Field } from '../components/Field'
import { FormError } from '../components/FormError'
import { useAuth } from '../hooks/useAuth'

/** Giriş ekranı. İlk şifre henüz değiştirilmediyse şifre değiştirme adımını gösterir. */
export function LoginPage() {
  const { user, setUser } = useAuth()
  const mustChangePassword = user?.mustChangePassword ?? false

  return (
    <main className="login-page">
      <section className="card login-card">
        <span className="brand-mark"><MonitorPlay size={22} /></span>
        <h1>{mustChangePassword ? 'Yeni şifrenizi belirleyin' : 'Yönetici girişi'}</h1>
        <p className="muted">
          {mustChangePassword
            ? 'İlk girişte kurulum şifresini değiştirmek zorunludur.'
            : 'Internet Cafe Management System'}
        </p>
        {mustChangePassword ? <ChangePasswordForm onChanged={setUser} /> : <LoginForm />}
      </section>
    </main>
  )
}

function LoginForm() {
  const { setUser, connectionError } = useAuth()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState(connectionError)
  const [isSending, setIsSending] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSending(true)
    setError('')
    try {
      setUser(await login(username, password))
    } catch (requestError) {
      setError(getErrorMessage(requestError))
      setIsSending(false)
    }
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <Field label="Kullanıcı adı">
        <input autoComplete="username" required autoFocus value={username} onChange={(event) => setUsername(event.target.value)} />
      </Field>
      <Field label="Şifre">
        <input type="password" autoComplete="current-password" required value={password} onChange={(event) => setPassword(event.target.value)} />
      </Field>
      <FormError message={error} />
      <button type="submit" className="button button-primary" disabled={isSending}>Giriş yap</button>
    </form>
  )
}
