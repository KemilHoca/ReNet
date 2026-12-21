import { ChevronLeft, ChevronRight } from 'lucide-react'
import { formatNumber } from '../utils/format'

interface PaginationProps {
  page: number
  pageSize: number
  totalCount: number
  onChange: (page: number) => void
}

export function Pagination({ page, pageSize, totalCount, onChange }: PaginationProps) {
  const pageCount = Math.max(1, Math.ceil(totalCount / pageSize))

  return (
    <footer className="pagination">
      <span className="muted">{formatNumber(totalCount)} kayıt</span>
      <div>
        <button type="button" className="icon-button" aria-label="Önceki sayfa" disabled={page <= 1} onClick={() => onChange(page - 1)}>
          <ChevronLeft size={18} />
        </button>
        <span>
          {page} / {pageCount}
        </span>
        <button type="button" className="icon-button" aria-label="Sonraki sayfa" disabled={page >= pageCount} onClick={() => onChange(page + 1)}>
          <ChevronRight size={18} />
        </button>
      </div>
    </footer>
  )
}
