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

  const reload = useCallback(async () => {
    const requestId = ++lastRequestId.current
    try {
      const result = await load()
      // Daha yeni bir istek başladıysa geç gelen eski yanıt yok sayılır.
      if (requestId !== lastRequestId.current) return
      setData(result)
      setError('')
    } catch (requestError) {
      if (requestId !== lastRequestId.current) return
      setError(getErrorMessage(requestError))
    }
  }, [load])

  useEffect(() => {
    reload()
    if (pollMs === 0) return

    const timer = setInterval(reload, pollMs)
    return () => clearInterval(timer)
  }, [reload, pollMs])

  return { data, error, isLoading: data === null && error === '', reload }
}
