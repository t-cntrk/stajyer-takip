import { useEffect, useState } from 'react'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { belgeYonuAdlari, stajTuruAdlari } from '../etiketler'
import type { BelgeTuru } from '../tipler'
import { BelgeTuruFormu } from './BelgeTuruFormu'

export function BelgeTurleri() {
  const [turler, setTurler] = useState<BelgeTuru[]>([])
  const [duzenlenen, setDuzenlenen] = useState<BelgeTuru | 'yeni' | null>(null)
  const [hata, setHata] = useState('')

  function yukle() {
    return api
      .getir<BelgeTuru[]>('/belge-turleri')
      .then(setTurler)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }

  useEffect(() => {
    yukle()
  }, [])

  async function tamamla() {
    await yukle()
    setDuzenlenen(null)
  }

  if (duzenlenen) {
    return (
      <BelgeTuruFormu
        tur={duzenlenen === 'yeni' ? null : duzenlenen}
        tamamla={tamamla}
        vazgec={() => setDuzenlenen(null)}
      />
    )
  }

  return (
    <>
      <div className="sayfa-basligi">
        <h1>Belge türleri</h1>
        <button type="button" onClick={() => setDuzenlenen('yeni')}>
          Belge türü ekle
        </button>
      </div>
      <p>Buradaki değişiklikler yalnızca bundan sonra kabul edilen başvurulara uygulanır.</p>
      {hata && <Bildirim tur="hata">{hata}</Bildirim>}
      <div className="tablo-kutusu">
        <table>
          <thead>
            <tr>
              <th>Ad</th>
              <th>Yön</th>
              <th>Zorunlu</th>
              <th>Staj türü</th>
              <th>Son tarih</th>
              <th>Kullanımda</th>
              <th>İşlem</th>
            </tr>
          </thead>
          <tbody>
            {turler.map((tur) => (
              <tr key={tur.id}>
                <td>{tur.ad}</td>
                <td>{belgeYonuAdlari[tur.yon]}</td>
                <td>{tur.zorunlu ? 'Evet' : 'Hayır'}</td>
                <td>{tur.gecerliStajTuru ? stajTuruAdlari[tur.gecerliStajTuru] : 'Her ikisi'}</td>
                <td>{tur.sonTarihGunu === null ? 'Yok' : `Stajdan ${tur.sonTarihGunu} gün önce`}</td>
                <td>{tur.aktif ? 'Evet' : 'Hayır'}</td>
                <td>
                  <button
                    type="button"
                    className="ikincil"
                    aria-label={`${tur.ad} türünü düzenle`}
                    onClick={() => setDuzenlenen(tur)}
                  >
                    Düzenle
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  )
}
