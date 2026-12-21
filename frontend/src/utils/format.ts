const TIME_ZONE = 'Europe/Istanbul'

const moneyFormat = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' })
const numberFormat = new Intl.NumberFormat('tr-TR')
const dateTimeFormat = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'medium', timeStyle: 'short', timeZone: TIME_ZONE })
const dateFormat = new Intl.DateTimeFormat('tr-TR', { dateStyle: 'medium', timeZone: TIME_ZONE })
const longDateFormat = new Intl.DateTimeFormat('tr-TR', { weekday: 'long', day: 'numeric', month: 'long', timeZone: TIME_ZONE })
const clockFormat = new Intl.DateTimeFormat('tr-TR', { hour: '2-digit', minute: '2-digit', timeZone: TIME_ZONE })
// "sv-SE" biçimi yyyy-MM-dd verir; tarih alanları ve API bu biçimi kullanır.
const isoDateFormat = new Intl.DateTimeFormat('sv-SE', { timeZone: TIME_ZONE })

/** Yalnızca gösterim içindir; gerçek tutar Backend'de daha hassas saklanır. */
export function formatMoney(amount: number): string {
  return moneyFormat.format(amount)
}

export function formatNumber(value: number): string {
  return numberFormat.format(value)
}

export function formatDateTime(utcDate: string): string {
  return dateTimeFormat.format(new Date(utcDate))
}

export function formatDate(utcDate: string): string {
  return dateFormat.format(new Date(utcDate))
}

export function formatLongDate(date: Date): string {
  return longDateFormat.format(date)
}

export function formatClock(date: Date): string {
  return clockFormat.format(date)
}

/** 3725 -> "01:02:05" */
export function formatDuration(totalSeconds: number): string {
  const hours = Math.floor(totalSeconds / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60
  return [hours, minutes, seconds].map((part) => String(part).padStart(2, '0')).join(':')
}

/** Türkiye'deki bugünün tarihi: "2026-12-21" */
export function getToday(): string {
  return isoDateFormat.format(new Date())
}

export function addDays(isoDate: string, days: number): string {
  const date = new Date(`${isoDate}T00:00:00Z`)
  date.setUTCDate(date.getUTCDate() + days)
  return date.toISOString().slice(0, 10)
}

/** Haftanın pazartesi gününü bulur. */
export function getWeekStart(isoDate: string): string {
  const day = new Date(`${isoDate}T00:00:00Z`).getUTCDay()
  const daysSinceMonday = (day + 6) % 7
  return addDays(isoDate, -daysSinceMonday)
}

export function getMonthStart(isoDate: string): string {
  return `${isoDate.slice(0, 8)}01`
}
