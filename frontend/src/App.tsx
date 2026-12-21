import { Navigate, Route, Routes } from 'react-router-dom'
import { LoadingState } from './components/DataStates'
import { useAuth } from './hooks/useAuth'
import { DashboardLayout } from './layouts/DashboardLayout'
import { ComputerSimulationPage } from './pages/ComputerSimulationPage'
import { ComputersPage } from './pages/ComputersPage'
import { CustomersPage } from './pages/CustomersPage'
import { DashboardPage } from './pages/DashboardPage'
import { LoginPage } from './pages/LoginPage'
import { PaymentsPage } from './pages/PaymentsPage'
import { RentalsPage } from './pages/RentalsPage'
import { ReportsPage } from './pages/ReportsPage'
import { SalonHomePage } from './pages/SalonHomePage'
import { SalonsPage } from './pages/SalonsPage'
import { SettingsPage } from './pages/SettingsPage'
import { SignInRequired } from './simulation/SignInRequired'
import { isAdminPanel } from './utils/config'

/** 5173 portunda yönetim panelini, salon portlarında bilgisayar simülasyonunu açar. */
export function App() {
  const { user, isChecking } = useAuth()
  const canUseApp = user !== null && !user.mustChangePassword

  if (isChecking) return <LoadingState />

  if (!isAdminPanel) return canUseApp ? <SimulationRoutes /> : <SignInRequired />

  return canUseApp ? <AdminRoutes /> : <LoginPage />
}

function AdminRoutes() {
  return (
    <Routes>
      <Route element={<DashboardLayout />}>
        <Route index element={<DashboardPage />} />
        <Route path="salons" element={<SalonsPage />} />
        <Route path="computers" element={<ComputersPage />} />
        <Route path="customers" element={<CustomersPage />} />
        <Route path="rentals" element={<RentalsPage />} />
        <Route path="payments" element={<PaymentsPage />} />
        <Route path="reports" element={<ReportsPage />} />
        <Route path="settings" element={<SettingsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}

function SimulationRoutes() {
  return (
    <Routes>
      <Route index element={<SalonHomePage />} />
      <Route path="computer/:computerId" element={<ComputerSimulationPage />} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
