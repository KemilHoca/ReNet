import { Banknote, CreditCard, NotebookPen, type LucideIcon } from 'lucide-react'
import type { SettlementOption } from '../types'

interface OptionInfo {
  value: SettlementOption
  label: string
  description: string
  icon: LucideIcon
}

const allOptions: OptionInfo[] = [
  { value: 'Cash', label: 'Nakit', description: 'Tamamı nakit alındı', icon: Banknote },
  { value: 'Card', label: 'Kart', description: 'Tamamı kartla alındı', icon: CreditCard },
  { value: 'Debt', label: 'Borç yaz', description: 'Ödenmedi', icon: NotebookPen },
]

interface PaymentOptionsProps {
  value: SettlementOption | null
  allowDebt: boolean
  onChange: (option: SettlementOption) => void
}

export function PaymentOptions({ value, allowDebt, onChange }: PaymentOptionsProps) {
  const options = allowDebt ? allOptions : allOptions.filter((option) => option.value !== 'Debt')

  return (
    <div className="payment-options" role="radiogroup" aria-label="Ödeme seçeneği">
      {options.map((option) => (
        <label key={option.value} className="payment-option">
          <input type="radio" name="payment-option" checked={value === option.value} onChange={() => onChange(option.value)} />
          <option.icon size={22} aria-hidden="true" />
          <strong>{option.label}</strong>
          <span className="muted">{option.description}</span>
        </label>
      ))}
    </div>
  )
}
