import {
  Armchair, ChartColumn, ClockFading, LayoutDashboard, LogOut, Monitor, Settings, UsersRound, Wallet,
  type LucideIcon,
} from 'lucide-react'
import { NavLink } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { Logo } from './Logo'

interface NavItem {
  path: string
  label: string
  icon: LucideIcon
}

const navItems: NavItem[] = [
  { path: '/', label: 'Genel Bakış', icon: LayoutDashboard },
  { path: '/salons', label: 'Salonlar', icon: Armchair },
  { path: '/computers', label: 'Bilgisayarlar', icon: Monitor },
  { path: '/customers', label: 'Müşteriler', icon: UsersRound },
  { path: '/rentals', label: 'Kiralamalar', icon: ClockFading },
  { path: '/payments', label: 'Ödemeler', icon: Wallet },
  { path: '/reports', label: 'Raporlar', icon: ChartColumn },
  { path: '/settings', label: 'Ayarlar', icon: Settings },
]

export function Sidebar() {
  const { user, logout } = useAuth()

  return (
    <aside className="sidebar">
      <div className="brand">
        <Logo className="brand-full" />
        <Logo variant="icon" className="brand-icon" />
        <small>İnternet Kafe Yönetimi</small>
      </div>
      <nav aria-label="Ana menü">
        {navItems.map((item) => (
          <NavLink key={item.path} to={item.path} end={item.path === '/'} title={item.label}>
            <item.icon size={19} aria-hidden="true" />
            <span>{item.label}</span>
          </NavLink>
        ))}
      </nav>
      <button type="button" className="logout-button" onClick={logout} title="Çıkış yap">
        <LogOut size={18} aria-hidden="true" />
        <span>Çıkış yap <small>{user?.username}</small></span>
      </button>
    </aside>
  )
}
