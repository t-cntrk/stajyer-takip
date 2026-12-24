import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { api, ApiHatasi } from './api'
import type { Kullanici } from './tipler'

type Oturum = {
  kullanici: Kullanici | null
  yukleniyor: boolean
  setKullanici: (kullanici: Kullanici | null) => void
}

const OturumContext = createContext<Oturum | null>(null)

export function OturumSaglayici({ children }: { children: ReactNode }) {
  const [kullanici, setKullanici] = useState<Kullanici | null>(null)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState('')

  useEffect(() => {
    api
      .getir<Kullanici>('/hesap/ben')
      .then(setKullanici)
      .catch((yakalanan: ApiHatasi) => {
        if (yakalanan.durum !== 401) {
          setHata(yakalanan.message)
        }
      })
      .finally(() => setYukleniyor(false))
  }, [])

  if (hata) {
    return (
      <main className="dar-sayfa">
        <h1>Bağlantı kurulamadı</h1>
        <p role="alert">{hata}</p>
        <button type="button" onClick={() => window.location.reload()}>
          Yeniden dene
        </button>
      </main>
    )
  }

  return <OturumContext value={{ kullanici, yukleniyor, setKullanici }}>{children}</OturumContext>
}

export function useOturum() {
  const oturum = useContext(OturumContext)

  if (!oturum) {
    throw new Error('useOturum, OturumSaglayici içinde kullanılmalıdır.')
  }

  return oturum
}
