import { Banknote, CreditCard } from 'lucide-react'
import type { Payment } from '../types'
import { formatDateTime, formatMoney } from '../utils/format'
import { paymentMethodLabels } from '../utils/labels'

export function PaymentTable({ payments }: { payments: Payment[] }) {
  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Tarih</th>
            <th>Müşteri</th>
            <th>Açıklama</th>
            <th>Yöntem</th>
            <th className="align-right">Tutar</th>
          </tr>
        </thead>
        <tbody>
          {payments.map((payment) => (
            <tr key={payment.id}>
              <td>{formatDateTime(payment.paidAt)}</td>
              <td><strong>{payment.customerName}</strong></td>
              <td>
                {payment.isDebtPayment ? 'Borç ödemesi' : 'Oturum ödemesi'}
                <span className="cell-note">{payment.allocations.map((item) => item.computerName).join(', ')}</span>
              </td>
              <td>
                <span className="icon-text">
                  {payment.method === 'Cash' ? <Banknote size={17} /> : <CreditCard size={17} />}
                  {paymentMethodLabels[payment.method]}
                </span>
              </td>
              <td className="align-right numeric"><strong>{formatMoney(payment.totalAmount)}</strong></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
