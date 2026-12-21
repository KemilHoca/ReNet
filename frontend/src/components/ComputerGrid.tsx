import { GripVertical } from 'lucide-react'
import { useState, type KeyboardEvent } from 'react'
import { getErrorMessage } from '../api/client'
import { reorderComputers } from '../api/computersApi'
import type { RentalWorkflow } from '../hooks/useRentalWorkflow'
import { useToast } from '../hooks/useToast'
import type { Computer } from '../types'
import { ComputerCard } from './ComputerCard'

interface ComputerGridProps {
  salonId: number
  computers: Computer[]
  workflow: RentalWorkflow
  onReordered: () => Promise<void>
}

/** movedId'yi targetId'nin bulunduğu sıraya taşır. */
function moveInList(ids: number[], movedId: number, targetId: number): number[] {
  const targetIndex = ids.indexOf(targetId)
  const newIds = ids.filter((id) => id !== movedId)
  newIds.splice(targetIndex, 0, movedId)
  return newIds
}

/** Salonun kartlarını gösterir ve tutamaçtan sürükleyerek (veya ok tuşlarıyla) sıralatır. */
export function ComputerGrid({ salonId, computers, workflow, onReordered }: ComputerGridProps) {
  const [draggedId, setDraggedId] = useState<number | null>(null)
  // Sürükleme ve kayıt sırasında geçici sıra; diğer zamanlarda null
  const [pendingOrder, setPendingOrder] = useState<number[] | null>(null)
  const showToast = useToast()

  const savedOrder = computers.map((computer) => computer.id)
  const order = pendingOrder ?? savedOrder
  const orderedComputers = order
    .map((id) => computers.find((computer) => computer.id === id))
    .filter((computer) => computer !== undefined)

  async function saveOrder(newOrder: number[]) {
    setPendingOrder(newOrder)
    try {
      await reorderComputers(salonId, newOrder)
      await onReordered()
    } catch (error) {
      showToast('error', getErrorMessage(error))
    }
    setPendingOrder(null)
  }

  function handleDragOver(targetId: number) {
    if (draggedId === null || draggedId === targetId) return
    setPendingOrder(moveInList(order, draggedId, targetId))
  }

  function handleDragEnd() {
    if (draggedId === null) return
    setDraggedId(null)
    if (order.join() !== savedOrder.join()) {
      saveOrder(order)
    } else {
      setPendingOrder(null)
    }
  }

  function handleKeyDown(event: KeyboardEvent, id: number) {
    const step = event.key === 'ArrowLeft' ? -1 : event.key === 'ArrowRight' ? 1 : 0
    const targetId = order[order.indexOf(id) + step]
    if (step === 0 || targetId === undefined) return
    event.preventDefault()
    saveOrder(moveInList(order, id, targetId))
  }

  return (
    <div className="computer-grid" onDragOver={(event) => draggedId !== null && event.preventDefault()}>
      {orderedComputers.map((computer) => (
        <div
          key={computer.id}
          className={computer.id === draggedId ? 'computer-slot is-dragged' : 'computer-slot'}
          onDragEnter={() => handleDragOver(computer.id)}
        >
          <ComputerCard
            computer={computer}
            workflow={workflow}
            dragHandle={
              <button
                type="button"
                className="drag-handle"
                draggable
                aria-label={`${computer.name} sırasını değiştir (sol ve sağ ok tuşları)`}
                title="Sıralamak için sürükleyin"
                onDragStart={(event) => {
                  const card = event.currentTarget.closest('.computer-card')
                  if (card) event.dataTransfer.setDragImage(card, 20, 20)
                  event.dataTransfer.effectAllowed = 'move'
                  event.dataTransfer.setData('text/plain', String(computer.id))
                  setDraggedId(computer.id)
                }}
                onDragEnd={handleDragEnd}
                onKeyDown={(event) => handleKeyDown(event, computer.id)}
              >
                <GripVertical size={17} />
              </button>
            }
          />
        </div>
      ))}
    </div>
  )
}
