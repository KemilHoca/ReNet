import { Plus } from 'lucide-react'
import { useState } from 'react'
import { getErrorMessage } from '../api/client'
import { deleteSalon, getSalons, startSalonHost } from '../api/salonsApi'
import { AppHeader } from '../components/AppHeader'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { Modal } from '../components/Modal'
import { SalonCard } from '../components/SalonCard'
import { SalonForm } from '../components/SalonForm'
import { useApiData } from '../hooks/useApiData'
import { useToast } from '../hooks/useToast'
import type { Salon } from '../types'

export function SalonsPage() {
  const { data: salons, error, isLoading, reload } = useApiData(getSalons)
  const [isCreating, setIsCreating] = useState(false)
  const [editedSalon, setEditedSalon] = useState<Salon | null>(null)
  const [deletedSalon, setDeletedSalon] = useState<Salon | null>(null)
  const showToast = useToast()

  function closeForm() {
    setIsCreating(false)
    setEditedSalon(null)
  }

  function handleSaved(salon: Salon) {
    closeForm()
    showToast('success', `${salon.name} kaydedildi. ${salon.address} açık.`)
    reload()
  }

  async function handleStartHost(salon: Salon) {
    try {
      await startSalonHost(salon.id)
      showToast('success', `${salon.address} açıldı.`)
    } catch (requestError) {
      showToast('error', getErrorMessage(requestError))
    }
    reload()
  }

  return (
    <>
      <AppHeader title="Salonlar" description="Her salon kendi localhost portunda yayın yapar.">
        <button type="button" className="button button-primary" onClick={() => setIsCreating(true)}>
          <Plus size={17} /> Salon ekle
        </button>
      </AppHeader>

      {isLoading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={reload} />}
      {salons?.length === 0 && <EmptyState title="Henüz salon yok" text="Bilgisayar eklemek için önce bir salon oluşturun." />}

      <div className="card-grid">
        {salons?.map((salon) => (
          <SalonCard
            key={salon.id}
            salon={salon}
            onEdit={() => setEditedSalon(salon)}
            onDelete={() => setDeletedSalon(salon)}
            onStartHost={() => handleStartHost(salon)}
          />
        ))}
      </div>

      {(isCreating || editedSalon) && (
        <Modal title={editedSalon ? 'Salonu düzenle' : 'Salon ekle'} onClose={closeForm}>
          <SalonForm salon={editedSalon ?? undefined} onSaved={handleSaved} onCancel={closeForm} />
        </Modal>
      )}

      {deletedSalon && (
        <ConfirmDialog
          title="Salonu sil"
          message={`${deletedSalon.name} listeden kaldırılacak ve ${deletedSalon.address} kapanacak. Geçmiş kiralamalar korunur.`}
          confirmLabel="Salonu sil"
          isDangerous
          onConfirm={async () => {
            await deleteSalon(deletedSalon.id)
            showToast('success', `${deletedSalon.name} silindi.`)
            reload()
          }}
          onClose={() => setDeletedSalon(null)}
        />
      )}
    </>
  )
}
