import { Moon, Sun } from 'lucide-react'
import { getSettings } from '../api/settingsApi'
import { AppHeader } from '../components/AppHeader'
import { ChangePasswordForm } from '../components/ChangePasswordForm'
import { ErrorState, LoadingState } from '../components/DataStates'
import { DefaultRateForm } from '../components/DefaultRateForm'
import { useApiData } from '../hooks/useApiData'
import { useTheme } from '../hooks/useTheme'
import { useToast } from '../hooks/useToast'

export function SettingsPage() {
  const { data: settings, error, isLoading, reload } = useApiData(getSettings)
  const { theme, setTheme } = useTheme()
  const showToast = useToast()

  return (
    <>
      <AppHeader title="Ayarlar" />
      <div className="settings-grid">
        <section className="card">
          <h2>Ücretlendirme</h2>
          {isLoading && <LoadingState />}
          {error && <ErrorState message={error} onRetry={reload} />}
          {settings && <DefaultRateForm initialRate={settings.defaultHourlyRate} />}
        </section>

        <section className="card">
          <h2>Tema</h2>
          <p className="muted">Tercih bu tarayıcıda saklanır.</p>
          <div className="segmented" role="group" aria-label="Tema">
            <button type="button" aria-pressed={theme === 'light'} onClick={() => setTheme('light')}><Sun size={16} /> Açık</button>
            <button type="button" aria-pressed={theme === 'dark'} onClick={() => setTheme('dark')}><Moon size={16} /> Koyu</button>
          </div>
        </section>

        <section className="card">
          <h2>Yönetici şifresi</h2>
          <ChangePasswordForm onChanged={() => showToast('success', 'Şifre değiştirildi.')} />
        </section>
      </div>
    </>
  )
}
