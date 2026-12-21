import { History, Pencil, Search, Trash2, UserPlus } from 'lucide-react'
import { useCallback, useState } from 'react'
import { deleteCustomer, searchCustomers } from '../api/customersApi'
import { ActionMenu } from '../components/ActionMenu'
import { AppHeader } from '../components/AppHeader'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { CustomerDetailModal } from '../components/CustomerDetailModal'
import { CustomerForm } from '../components/CustomerForm'
import { EmptyState, ErrorState, LoadingState } from '../components/DataStates'
import { Modal } from '../components/Modal'
import { useApiData } from '../hooks/useApiData'
import { useToast } from '../hooks/useToast'
import type { Customer } from '../types'
import { formatDate, formatMoney } from '../utils/format'

type OpenDialog = { type: 'create' } | { type: 'edit' | 'delete' | 'detail'; customer: Customer }

export function CustomersPage() {
  const [search, setSearch] = useState('')
  const loadCustomers = useCallback(() => searchCustomers(search), [search])
  const { data: customers, error, isLoading, reload } = useApiData(loadCustomers)
  const [dialog, setDialog] = useState<OpenDialog | null>(null)
  const showToast = useToast()

  function closeDialog() {
    setDialog(null)
  }

  function handleSaved(customer: Customer) {
    closeDialog()
    showToast('success', `${customer.firstName} ${customer.lastName} hazır.`)
    reload()
  }

  return (
    <>
      <AppHeader title="Müşteriler" description="Kayıtlı müşteriler, geçmişleri ve borçları">
        <button type="button" className="button button-primary" onClick={() => setDialog({ type: 'create' })}>
          <UserPlus size={17} /> Müşteri ekle
        </button>
      </AppHeader>

      <div className="toolbar">
        <div className="search-box">
          <Search size={17} aria-hidden="true" />
          <input type="search" placeholder="Ad, soyad veya telefon ara" aria-label="Müşteri ara" value={search} onChange={(event) => setSearch(event.target.value)} />
        </div>
      </div>

      {isLoading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={reload} />}
      {customers?.length === 0 && (
        <EmptyState title="Müşteri bulunamadı" text={search ? 'Aramayı değiştirin veya yeni müşteri ekleyin.' : 'İlk müşteriyi ekleyin.'} />
      )}

      {customers && customers.length > 0 && (
        <div className="card card-flush table-wrap">
          <table>
            <thead>
              <tr>
                <th>Müşteri</th>
                <th>Telefon</th>
                <th>Kayıt tarihi</th>
                <th className="align-right">Kiralama</th>
                <th className="align-right">Borç</th>
                <th><span className="visually-hidden">İşlemler</span></th>
              </tr>
            </thead>
            <tbody>
              {customers.map((customer) => (
                <tr key={customer.id}>
                  <td>
                    <strong>{customer.firstName} {customer.lastName}</strong>
                    {customer.hasOpenRental && <span className="cell-note">Şu anda kiralaması var</span>}
                  </td>
                  <td className="numeric">{customer.phone ?? '—'}</td>
                  <td>{formatDate(customer.createdAt)}</td>
                  <td className="align-right numeric">{customer.rentalCount}</td>
                  <td className="align-right numeric">
                    {customer.totalDebt > 0 ? <span className="text-danger">{formatMoney(customer.totalDebt)}</span> : '—'}
                  </td>
                  <td className="cell-actions">
                    <button type="button" className="button button-small" onClick={() => setDialog({ type: 'detail', customer })}>
                      <History size={15} /> Geçmiş
                    </button>
                    <ActionMenu
                      label={`${customer.firstName} ${customer.lastName} işlemleri`}
                      items={[
                        { label: 'Düzenle', icon: Pencil, onSelect: () => setDialog({ type: 'edit', customer }) },
                        { label: 'Sil', icon: Trash2, isDangerous: true, onSelect: () => setDialog({ type: 'delete', customer }) },
                      ]}
                    />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {dialog?.type === 'create' && (
        <Modal title="Müşteri ekle" onClose={closeDialog}>
          <CustomerForm onDone={handleSaved} onCancel={closeDialog} />
        </Modal>
      )}
      {dialog?.type === 'edit' && (
        <Modal title="Müşteriyi düzenle" description="Geçmiş kiralamalardaki isim değişmez." onClose={closeDialog}>
          <CustomerForm customer={dialog.customer} onDone={handleSaved} onCancel={closeDialog} />
        </Modal>
      )}
      {dialog?.type === 'detail' && (
        <CustomerDetailModal customer={dialog.customer} onChanged={reload} onClose={closeDialog} />
      )}
      {dialog?.type === 'delete' && (
        <ConfirmDialog
          title="Müşteriyi sil"
          message={`${dialog.customer.firstName} ${dialog.customer.lastName} listeden kaldırılacak. Kiralama geçmişi varsa korunur.`}
          confirmLabel="Müşteriyi sil"
          isDangerous
          onConfirm={async () => {
            await deleteCustomer(dialog.customer.id)
            showToast('success', 'Müşteri silindi.')
            reload()
          }}
          onClose={closeDialog}
        />
      )}
    </>
  )
}
