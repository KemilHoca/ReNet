import { useCallback, useEffect, useRef, useState } from 'react'
import { getErrorMessage } from '../api/client'

/**
 * API'den veri okur; yükleniyor ve hata durumlarını yönetir.
 * load fonksiyonu değişince (örneğin filtre değişince) veri yeniden okunur.
 * Bu yüzden load ya modül düzeyinde bir fonksiyon olmalı ya da useCallback ile sarılmalıdır.
 *
 * pollMs verilirse veri arka planda düzenli olarak tazelenir.
 */
export function useApiData<T>(load: () => Promise<T>, pollMs = 0) {
  const [data, setData] = useState<T | null>(null)
  const [error, setError] = useState('')
  const lastRequestId = useRef(0)
  const lastShownId = useRef(0)

  const reload = useCallback(async () => {
    const requestId = ++lastRequestId.current

    // Daha yeni bir isteğin yanıtı gösterildiyse geç gelen eski yanıt yok sayılır.
    // Yeni isteğin yalnızca başlamış olması yetmez; yoksa yavaş bağlantıda ekran hiç güncellenmezdi.
    function isOutdated() {
      if (requestId < lastShownId.current) return true
      lastShownId.current = requestId
      return false
    }

    try {
      const result = await load()
      if (isOutdated()) return
      setData(result)
      setError('')
    } catch (requestError) {
      if (isOutdated()) return
      setError(getErrorMessage(requestError))
    }
  }, [load])

  useEffect(() => {
    // Filtre değiştiyse önceki filtreye ait yanıtlar artık gösterilmez.
    lastShownId.current = lastRequestId.current + 1
    reload()
    if (pollMs === 0) return

    const timer = setInterval(reload, pollMs)
    return () => clearInterval(timer)
  }, [reload, pollMs])

  return { data, error, isLoading: data === null && error === '', reload }
}
