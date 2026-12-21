import { BadgeTurkishLira, Plus } from 'lucide-react'
import { useState } from 'react'
import { deleteComputer, getComputers } from '../api/computersApi'
import { getSalons } from '../api/salonsApi'
import { getSettings } from '../api/settingsApi'
import { AppHeader } from '../components/AppHeader'
import { ComputerForm } from '../components/ComputerForm'
import { ComputerTable } from '../components/ComputerTable'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { Modal } from '../components/Modal'
import { MoveComputerModal } from '../components/MoveComputerModal'
import { PriceModal } from '../components/PriceModal'
import { useApiData } from '../hooks/useApiData'
import { useToast } from '../hooks/useToast'
import type { Computer } from '../types'

type OpenDialog =
  | { type: 'create' }
  | { type: 'edit'; computer: Computer }
  | { type: 'move'; computer: Computer }
  | { type: 'delete'; computer: Computer }
  | { type: 'price'; computers: Computer[] }

async function loadPageData() {
  const [computers, salons, settings] = await Promise.all([getComputers(), getSalons(), getSettings()])
  return { computers, salons, settings }
}

export function ComputersPage() {
  const { data, error, isLoading, reload } = useApiData(loadPageData)
  const [salonFilter, setSalonFilter] = useState(0)
  const [selectedIds, setSelectedIds] = useState<number[]>([])
  const [dialog, setDialog] = useState<OpenDialog | null>(null)
  const showToast = useToast()

  if (isLoading) return <LoadingState />
  if (!data) return <ErrorState message={error} onRetry={reload} />

  const { computers, salons, settings } = data
  const visibleComputers = computers.filter((computer) => salonFilter === 0 || computer.salonId === salonFilter)
  const selectedComputers = computers.filter((computer) => selectedIds.includes(computer.id))

  function closeDialog() {
    setDialog(null)
  }

  function finish(message: string) {
    closeDialog()
    setSelectedIds([])
    showToast('success', message)
    reload()
  }

  return (
    <>
      <AppHeader title="Bilgisayarlar" description={`${computers.length} bilgisayar. Kart sırasını Genel Bakış ekranında sürükleyerek değiştirebilirsiniz.`}>
        <button
          type="button" className="button button-primary" disabled={salons.length === 0}
          title={salons.length === 0 ? 'Bilgisayar eklemek için önce salon oluşturmalısınız.' : undefined}
          onClick={() => setDialog({ type: 'create' })}
        >
          <Plus size={17} /> Bilgisayar ekle
        </button>
      </AppHeader>

      {salons.length === 0 && (
        <p className="notice notice-warning">Bilgisayar eklemek için önce salon oluşturmalısınız.</p>
      )}

      <div className="toolbar">
        <select aria-label="Salona göre filtrele" value={salonFilter} onChange={(event) => { setSalonFilter(Number(event.target.value)); setSelectedIds([]) }}>
          <option value={0}>Bütün salonlar</option>
          {salons.map((salon) => <option key={salon.id} value={salon.id}>{salon.name}</option>)}
        </select>
        <button
          type="button" className="button" disabled={selectedComputers.length === 0}
          onClick={() => setDialog({ type: 'price', computers: selectedComputers })}
        >
          <BadgeTurkishLira size={17} />
          {selectedComputers.length === 0 ? 'Toplu fiyat için bilgisayar seçin' : `${selectedComputers.length} bilgisayarın ücretini değiştir`}
        </button>
      </div>

      {visibleComputers.length === 0 ? (
        <EmptyState title="Gösterilecek bilgisayar yok" />
      ) : (
        <div className="card card-flush">
          <ComputerTable
            computers={visibleComputers}
            selectedIds={selectedIds}
            onSelectionChange={setSelectedIds}
            onEdit={(computer) => setDialog({ type: 'edit', computer })}
            onPrice={(computer) => setDialog({ type: 'price', computers: [computer] })}
            onMove={(computer) => setDialog({ type: 'move', computer })}
            onDelete={(computer) => setDialog({ type: 'delete', computer })}
          />
        </div>
      )}

      {(dialog?.type === 'create' || dialog?.type === 'edit') && (
        <Modal title={dialog.type === 'edit' ? 'Bilgisayarı düzenle' : 'Bilgisayar ekle'} onClose={closeDialog}>
          <ComputerForm
            computer={dialog.type === 'edit' ? dialog.computer : undefined}
            salons={salons}
            defaultHourlyRate={settings.defaultHourlyRate}
            onSaved={(computer) => finish(`${computer.name} kaydedildi.`)}
            onCancel={closeDialog}
          />
        </Modal>
      )}
      {dialog?.type === 'move' && (
        <MoveComputerModal
          computer={dialog.computer} salons={salons} onClose={closeDialog}
          onMoved={(computer) => finish(`${computer.name}, ${computer.salonName} salonuna taşındı.`)}
        />
      )}
      {dialog?.type === 'price' && (
        <PriceModal computers={dialog.computers} onClose={closeDialog} onSaved={() => finish('Saatlik ücret güncellendi.')} />
      )}
      {dialog?.type === 'delete' && (
        <ConfirmDialog
          title="Bilgisayarı sil"
          message={`${dialog.computer.name} listeden kaldırılacak. Geçmiş kiralama ve ödemeleri korunur.`}
          confirmLabel="Bilgisayarı sil"
          isDangerous
          onConfirm={async () => {
            await deleteComputer(dialog.computer.id)
            finish(`${dialog.computer.name} silindi.`)
          }}
          onClose={closeDialog}
        />
      )}
    </>
  )
}
