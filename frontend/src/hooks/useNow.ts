import { useEffect, useState } from 'react'

/** Her saniye güncellenen saat (kilit ekranı ve görev çubuğu için) */
export function useNow(): Date {
  const [now, setNow] = useState(() => new Date())

  useEffect(() => {
    const timer = setInterval(() => setNow(new Date()), 1000)
    return () => clearInterval(timer)
  }, [])

  return now
}
