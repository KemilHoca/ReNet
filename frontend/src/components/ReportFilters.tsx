import { addDays, getMonthStart, getToday, getWeekStart } from '../utils/format'

export type ReportType = 'daily' | 'weekly' | 'monthly' | 'custom'

export interface ReportRange {
  type: ReportType
  from: string
  to: string
}

const presets: { type: ReportType; label: string }[] = [
  { type: 'daily', label: 'Günlük' },
  { type: 'weekly', label: 'Haftalık' },
  { type: 'monthly', label: 'Aylık' },
]

/** Hazır raporlar içinde bulunulan günü, haftayı ve ayı kapsar. */
export function createPresetRange(type: ReportType): ReportRange {
  const today = getToday()
  if (type === 'weekly') {
    const start = getWeekStart(today)
    return { type, from: start, to: addDays(start, 6) }
  }
  if (type === 'monthly') return { type, from: getMonthStart(today), to: today }
  return { type, from: today, to: today }
}

interface ReportFiltersProps {
  range: ReportRange
  onChange: (range: ReportRange) => void
}

export function ReportFilters({ range, onChange }: ReportFiltersProps) {
  function changeDate(field: 'from' | 'to', value: string) {
    // Tarih alanı temizlenirse son geçerli aralık korunur.
    if (value) onChange({ ...range, type: 'custom', [field]: value })
  }

  return (
    <div className="toolbar">
      <div className="segmented" role="group" aria-label="Rapor türü">
        {presets.map((preset) => (
          <button key={preset.type} type="button" aria-pressed={range.type === preset.type} onClick={() => onChange(createPresetRange(preset.type))}>
            {preset.label}
          </button>
        ))}
      </div>
      <label className="inline-field">Başlangıç <input type="date" value={range.from} onChange={(event) => changeDate('from', event.target.value)} /></label>
      <label className="inline-field">Bitiş <input type="date" value={range.to} onChange={(event) => changeDate('to', event.target.value)} /></label>
    </div>
  )
}
