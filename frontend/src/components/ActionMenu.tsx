import { EllipsisVertical, type LucideIcon } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'

export interface MenuItem {
  label: string
  icon: LucideIcon
  isDangerous?: boolean
  onSelect: () => void
}

/** Kart ve tablo satırlarındaki "üç nokta" menüsü */
export function ActionMenu({ label, items }: { label: string; items: MenuItem[] }) {
  const [isOpen, setIsOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement>(null)

  // Dışarı tıklanınca veya Esc'ye basılınca kapanır.
  useEffect(() => {
    if (!isOpen) return

    function handleClick(event: MouseEvent) {
      if (!menuRef.current?.contains(event.target as Node)) setIsOpen(false)
    }
    function handleKey(event: KeyboardEvent) {
      if (event.key === 'Escape') setIsOpen(false)
    }

    document.addEventListener('mousedown', handleClick)
    document.addEventListener('keydown', handleKey)
    return () => {
      document.removeEventListener('mousedown', handleClick)
      document.removeEventListener('keydown', handleKey)
    }
  }, [isOpen])

  function handleSelect(item: MenuItem) {
    setIsOpen(false)
    item.onSelect()
  }

  return (
    <div className="menu" ref={menuRef}>
      <button
        type="button"
        className="icon-button"
        aria-label={label}
        title={label}
        aria-expanded={isOpen}
        onClick={() => setIsOpen(!isOpen)}
      >
        <EllipsisVertical size={18} />
      </button>
      {isOpen && (
        <div className="menu-list">
          {items.map((item) => (
            <button
              key={item.label}
              type="button"
              className={item.isDangerous ? 'menu-item menu-item-danger' : 'menu-item'}
              onClick={() => handleSelect(item)}
            >
              <item.icon size={16} />
              {item.label}
            </button>
          ))}
        </div>
      )}
    </div>
  )
}
