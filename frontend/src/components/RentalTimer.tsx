import { useRentalClock } from '../hooks/useRentalClock'
import type { Rental } from '../types'
import { formatDuration } from '../utils/format'

/** Saniyede bir ilerleyen kullanım süresi */
export function RentalTimer({ rental }: { rental: Rental }) {
  const seconds = useRentalClock(rental)
  return <span className="numeric">{formatDuration(seconds)}</span>
}
