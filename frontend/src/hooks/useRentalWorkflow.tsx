import { useState, type ReactNode } from 'react'
import { getErrorMessage } from '../api/client'
import { runRentalAction, type RentalAction } from '../api/rentalsApi'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { PaymentModal } from '../components/PaymentModal'
import { RentalForm } from '../components/RentalForm'
import type { Computer, Rental } from '../types'
import { useToast } from './useToast'

type OpenDialog =
  | { type: 'start'; computer: Computer }
  | { type: 'end'; rental: Rental }
  | { type: 'cancel'; rental: Rental }
  | { type: 'payment'; rental: Rental }

export interface RentalWorkflow {
  start: (computer: Computer) => void
  end: (rental: Rental) => void
  cancel: (rental: Rental) => void
  pay: (rental: Rental) => void
  run: (rental: Rental, action: RentalAction, successMessage: string) => Promise<void>
  /** Sayfanın sonuna eklenmesi gereken pencereler */
  dialogs: ReactNode
}

/**
 * Kiralama akışını (başlat → sonlandır → tahsilat, iptal) tek yerde toplar.
 * Genel Bakış, Kiralamalar ve simülasyon ekranı aynı akışı kullanır.
 */
export function useRentalWorkflow(onChanged: () => void): RentalWorkflow {
  const [dialog, setDialog] = useState<OpenDialog | null>(null)
  const showToast = useToast()

  function closeDialog() {
    setDialog(null)
  }

  function finish(message: string) {
    closeDialog()
    showToast('success', message)
    onChanged()
  }

  async function run(rental: Rental, action: RentalAction, successMessage: string) {
    try {
      await runRentalAction(rental.id, action)
      showToast('success', successMessage)
    } catch (error) {
      showToast('error', getErrorMessage(error))
    }
    onChanged()
  }

  let dialogs: ReactNode = null

  if (dialog?.type === 'start') {
    dialogs = (
      <RentalForm
        computer={dialog.computer}
        onStarted={() => finish(`${dialog.computer.name} açıldı, süre başladı.`)}
        onClose={closeDialog}
      />
    )
  }

  if (dialog?.type === 'end') {
    dialogs = (
      <ConfirmDialog
        title="Kiralamayı sonlandır"
        message={`${dialog.rental.customerName} için süre durdurulup kesin tutar hesaplanacak. Bu işlem geri alınamaz.`}
        confirmLabel="Sonlandır ve tahsilata geç"
        onConfirm={async () => {
          const endedRental = await runRentalAction(dialog.rental.id, 'complete')
          onChanged()
          setDialog({ type: 'payment', rental: endedRental })
        }}
        // Onaydan sonra tahsilat penceresi açılmışsa onu kapatma.
        onClose={() => setDialog((current) => (current?.type === 'end' ? null : current))}
      />
    )
  }

  if (dialog?.type === 'cancel') {
    dialogs = (
      <ConfirmDialog
        title="Kiralamayı iptal et"
        message={`${dialog.rental.computerName} ücret alınmadan kapatılacak. İptal kaydı geçmişte görünür, raporlara girmez.`}
        confirmLabel="Kiralamayı iptal et"
        isDangerous
        onConfirm={async () => {
          await runRentalAction(dialog.rental.id, 'cancel')
          showToast('success', 'Kiralama ücretsiz iptal edildi.')
          onChanged()
        }}
        onClose={closeDialog}
      />
    )
  }

  if (dialog?.type === 'payment') {
    dialogs = (
      <PaymentModal
        rental={dialog.rental}
        onSettled={(option) =>
          finish(option === 'Debt' ? 'Tutar borç olarak kaydedildi, bilgisayar kapandı.' : 'Tahsilat kaydedildi, bilgisayar kapandı.')
        }
        onClose={closeDialog}
      />
    )
  }

  return {
    start: (computer) => setDialog({ type: 'start', computer }),
    end: (rental) => setDialog({ type: 'end', rental }),
    cancel: (rental) => setDialog({ type: 'cancel', rental }),
    pay: (rental) => setDialog({ type: 'payment', rental }),
    run,
    dialogs,
  }
}
