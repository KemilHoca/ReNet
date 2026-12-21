import { useState } from 'react'

export type Theme = 'light' | 'dark'

const STORAGE_KEY = 'internet-cafe-theme'

function readSavedTheme(): Theme {
  return localStorage.getItem(STORAGE_KEY) === 'dark' ? 'dark' : 'light'
}

/** Uygulama açılırken kayıtlı temayı uygular (main.tsx çağırır). */
export function applySavedTheme() {
  document.documentElement.dataset.theme = readSavedTheme()
}

export function useTheme() {
  const [theme, setThemeState] = useState<Theme>(readSavedTheme)

  function setTheme(newTheme: Theme) {
    localStorage.setItem(STORAGE_KEY, newTheme)
    document.documentElement.dataset.theme = newTheme
    setThemeState(newTheme)
  }

  return { theme, setTheme }
}
