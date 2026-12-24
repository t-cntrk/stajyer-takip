import { useState } from 'react'
import { ApiHatasi } from './api'

export function useIslem() {
  const [bekliyor, setBekliyor] = useState(false)
  const [hata, setHata] = useState<ApiHatasi | null>(null)

  async function calistir(islem: () => Promise<void>) {
    setBekliyor(true)
    setHata(null)

    try {
      await islem()
    } catch (yakalanan) {
      setHata(yakalanan instanceof ApiHatasi ? yakalanan : new ApiHatasi(0, 'Beklenmeyen bir hata oluştu.'))
    } finally {
      setBekliyor(false)
    }
  }

  return { bekliyor, hata, calistir }
}
