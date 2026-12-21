import { useEffect, useState } from 'react'
import type { Rental } from '../types'

/**
 * Kullanım süresini her saniye ilerletir. Başlangıç değeri Backend'den gelir;
 * tarayıcı yalnızca son yanıttan bu yana geçen zamanı ekler. Bu nedenle sayfa
 * yenilense veya bilgisayarın saati yanlış olsa bile sayaç doğru kalır.
 */
export function useRentalClock(rental: Rental): number {
  const [seconds, setSeconds] = useState(rental.billableSeconds)

  useEffect(() => {
    const receivedAt = performance.now()

    function update() {
      const passed = rental.status === 'Active' ? performance.now() - receivedAt : 0
      setSeconds(Math.floor((rental.elapsedMilliseconds + passed) / 1000))
    }

    update()
    if (rental.status !== 'Active') return

    const timer = setInterval(update, 250)
    return () => clearInterval(timer)
  }, [rental])

  return seconds
}
