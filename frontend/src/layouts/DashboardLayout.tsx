import { Outlet } from 'react-router-dom'
import { AppFooter } from '../components/AppFooter'
import { Sidebar } from '../components/Sidebar'

/** Yönetim sayfalarının ortak düzeni: sabit menü + sayfa içeriği */
export function DashboardLayout() {
  return (
    <div className="app-layout">
      <Sidebar />
      <div className="app-content">
        <main>
          <Outlet />
        </main>
        <AppFooter />
      </div>
    </div>
  )
}
