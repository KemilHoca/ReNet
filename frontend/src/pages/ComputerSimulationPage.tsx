import { MonitorOff, TriangleAlert, Wallet } from 'lucide-react'
import { useCallback, useEffect } from 'react'
import { useParams } from 'react-router-dom'
import { getComputer } from '../api/computersApi'
import { LoadingState } from '../components/DataStates'
import { useApiData } from '../hooks/useApiData'
import { useRentalWorkflow } from '../hooks/useRentalWorkflow'
import { SimulationMessage } from '../simulation/SimulationMessage'
import { VirtualComputer } from '../simulation/VirtualComputer'
import { ADMIN_URL } from '../utils/config'
import { formatMoney } from '../utils/format'

const REFRESH_MS = 2000

/** http://localhost:{salon portu}/computer/{id} adresindeki sanal bilgisayar */
export function ComputerSimulationPage() {
  const computerId = Number(useParams().computerId)
  const loadComputer = useCallback(() => getComputer(computerId), [computerId])
  const { data: computer, error, isLoading, reload } = useApiData(loadComputer, REFRESH_MS)
  const workflow = useRentalWorkflow(reload)

  useEffect(() => {
    if (computer) document.title = `${computer.name} · ${computer.salonName}`
  }, [computer])

  if (isLoading) return <LoadingState />
  if (!computer || error) {
    return <SimulationMessage icon={TriangleAlert} title="Bilgisayar açılamadı" text={error} />
  }

  // Bilgisayar başka salona taşındıysa eski porttan açılmaz.
  if (new URL(computer.simulationUrl).port !== window.location.port) {
    return (
      <SimulationMessage icon={TriangleAlert} title="Bu bilgisayar başka salonda" text={`${computer.name} artık ${computer.salonName} içinde.`}>
        <a className="sim-button sim-button-primary" href={computer.simulationUrl}>Yeni adresine git</a>
      </SimulationMessage>
    )
  }

  const rental = computer.openRental

  if (!rental) {
    return (
      <SimulationMessage icon={MonitorOff} title={`${computer.name} kapalı`} text="Yönetici bir müşteri atayıp kiralamayı başlattığında ekran kendiliğinden açılır.">
        <a className="sim-button" href={ADMIN_URL}>Yönetim paneline git</a>
      </SimulationMessage>
    )
  }

  if (rental.status === 'AwaitingPayment') {
    return (
      <>
        <SimulationMessage icon={Wallet} title="Oturum sona erdi" text={`${rental.customerName} · toplam ${formatMoney(rental.totalAmount ?? 0)}. Tahsilat veya borç kaydından sonra bilgisayar kapanır.`}>
          <button type="button" className="sim-button sim-button-primary" onClick={() => workflow.pay(rental)}>Tahsilatı tamamla</button>
        </SimulationMessage>
        {workflow.dialogs}
      </>
    )
  }

  return (
    <>
      <VirtualComputer computer={computer} rental={rental} workflow={workflow} />
      {workflow.dialogs}
    </>
  )
}
