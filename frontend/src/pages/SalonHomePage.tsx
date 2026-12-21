import { Monitor, TriangleAlert } from 'lucide-react'
import { Link } from 'react-router-dom'
import { getSalonComputers } from '../api/computersApi'
import { getSalonByPort } from '../api/salonsApi'
import { LoadingState } from '../components/DataStates'
import { Logo } from '../components/Logo'
import { useApiData } from '../hooks/useApiData'
import { SimulationMessage } from '../simulation/SimulationMessage'
import { computerStatusLabels } from '../utils/labels'

/** Sayfanın açıldığı porttan salonu bulur ve bilgisayarlarını getirir. */
async function loadSalonOfThisPort() {
  const salon = await getSalonByPort(window.location.port)
  const computers = await getSalonComputers(salon.id)
  return { salon, computers }
}

/** Salon portunun ana sayfası (örneğin http://localhost:5201) */
export function SalonHomePage() {
  const { data, error, isLoading } = useApiData(loadSalonOfThisPort, 5000)

  if (isLoading) return <LoadingState />
  if (!data) return <SimulationMessage icon={TriangleAlert} title="Salon açılamadı" text={error} />

  return (
    <main className="salon-home">
      <header>
        <Logo />
        <h1>{data.salon.name}</h1>
        <p>{data.salon.salonType} · {data.salon.address}</p>
      </header>
      <div className="salon-home-grid">
        {data.computers.map((computer) => (
          <Link key={computer.id} to={`/computer/${computer.id}`} className={`salon-home-computer is-${computer.status.toLowerCase()}`}>
            <Monitor size={34} strokeWidth={1.5} aria-hidden="true" />
            <strong>{computer.name}</strong>
            <span>{computerStatusLabels[computer.status]}</span>
          </Link>
        ))}
      </div>
      {data.computers.length === 0 && <p>Bu salonda bilgisayar yok.</p>}
    </main>
  )
}
