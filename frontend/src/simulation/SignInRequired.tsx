import { KeyRound } from 'lucide-react'
import { useAuth } from '../hooks/useAuth'
import { ADMIN_URL } from '../utils/config'
import { SimulationMessage } from './SimulationMessage'

/** Salon ekranları yönetim panelinin oturumunu kullanır; ayrı giriş formu yoktur. */
export function SignInRequired() {
  const { connectionError, checkSession } = useAuth()

  return (
    <SimulationMessage
      icon={KeyRound}
      title={connectionError ? 'Bağlantı kurulamadı' : 'Yönetici girişi gerekli'}
      text={connectionError || 'Bu ekranı açmak için önce yönetim panelinde giriş yapın, sonra buraya dönün.'}
    >
      <a className="sim-button" href={ADMIN_URL} target="_blank" rel="noreferrer">Yönetim panelini aç</a>
      <button type="button" className="sim-button sim-button-primary" onClick={checkSession}>Tekrar dene</button>
    </SimulationMessage>
  )
}
