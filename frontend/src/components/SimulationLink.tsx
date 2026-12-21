import { ExternalLink } from 'lucide-react'
import type { Computer } from '../types'

/** Bilgisayar ekranını yeni sekmede açar. Salon portu kapalıysa bağlantı kullanılamaz. */
export function SimulationLink({ computer }: { computer: Computer }) {
  if (!computer.isSimulationAvailable) {
    return (
      <span className="icon-button is-disabled" title="Salon portu kapalı. Salonlar sayfasından portu açın.">
        <ExternalLink size={17} />
      </span>
    )
  }

  const label = `${computer.name} ekranını yeni sekmede aç`
  return (
    <a className="icon-button" href={computer.simulationUrl} target="_blank" rel="noreferrer" aria-label={label} title={label}>
      <ExternalLink size={17} />
    </a>
  )
}
