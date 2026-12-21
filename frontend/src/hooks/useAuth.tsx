import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import * as authApi from '../api/authApi'
import { ApiError, getErrorMessage, UNAUTHORIZED_EVENT } from '../api/client'
import type { CurrentUser } from '../types'

interface AuthContextValue {
  user: CurrentUser | null
  isChecking: boolean
  connectionError: string
  setUser: (user: CurrentUser | null) => void
  checkSession: () => Promise<void>
  logout: () => Promise<void>
}

const AuthContext = createContext<AuthContextValue | null>(null)

/** Giriş yapan yöneticiyi bütün sayfalara sağlar. */
export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null)
  const [isChecking, setIsChecking] = useState(true)
  const [connectionError, setConnectionError] = useState('')

  async function checkSession() {
    setIsChecking(true)
    setConnectionError('')
    try {
      setUser(await authApi.getCurrentUser())
    } catch (error) {
      setUser(null)
      // 401 yalnızca "giriş yapılmamış" demektir, hata olarak gösterilmez.
      const isNotSignedIn = error instanceof ApiError && error.status === 401
      if (!isNotSignedIn) setConnectionError(getErrorMessage(error))
    }
    setIsChecking(false)
  }

  async function logout() {
    await authApi.logout()
    setUser(null)
  }

  useEffect(() => {
    checkSession()
    const handleUnauthorized = () => setUser(null)
    window.addEventListener(UNAUTHORIZED_EVENT, handleUnauthorized)
    return () => window.removeEventListener(UNAUTHORIZED_EVENT, handleUnauthorized)
  }, [])

  return (
    <AuthContext.Provider value={{ user, isChecking, connectionError, setUser, checkSession, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth, AuthProvider içinde kullanılmalıdır.')
  return context
}
