import { useEffect, useState } from 'react'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { Sayfalama } from '../bilesenler/Sayfalama'
import { denetimIslemAdlari, zamanYaz } from '../etiketler'
import type { DenetimKaydi, Sayfa } from '../tipler'

export function DenetimKayitlari() {
  const [islem, setIslem] = useState('')
  const [sayfa, setSayfa] = useState(1)
  const [sonuc, setSonuc] = useState<Sayfa<DenetimKaydi> | null>(null)
  const [hata, setHata] = useState('')

  useEffect(() => {
    api
      .getir<Sayfa<DenetimKaydi>>(`/denetim?sayfa=${sayfa}${islem && `&islem=${islem}`}`)
      .then(setSonuc)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }, [islem, sayfa])

  return (
    <>
      <h1>Denetim kaydı</h1>
      <div className="filtreler">
        <SecimAlani
          etiket="İşlem"
          bosSecenek="Hepsi"
          secenekler={denetimIslemAdlari}
          value={islem}
          onChange={(olay) => {
            setSayfa(1)
            setIslem(olay.target.value)
          }}
        />
      </div>
      {hata && <Bildirim tur="hata">{hata}</Bildirim>}
      {sonuc?.toplam === 0 && <p>Kayıt yok.</p>}
      {sonuc && sonuc.toplam > 0 && (
        <>
          <div className="tablo-kutusu">
            <table>
              <thead>
                <tr>
                  <th>Zaman</th>
                  <th>Yapan</th>
                  <th>İşlem</th>
                  <th>Nesne</th>
                  <th>Ayrıntı</th>
                </tr>
              </thead>
              <tbody>
                {sonuc.kayitlar.map((kayit) => (
                  <tr key={kayit.id}>
                    <td>{zamanYaz(kayit.zaman)}</td>
                    <td>{kayit.yapanEposta}</td>
                    <td>{denetimIslemAdlari[kayit.islem]}</td>
                    <td>{kayit.nesne}</td>
                    <td>{kayit.ayrinti}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Sayfalama sonuc={sonuc} birim="kayıt" sayfaDegistir={setSayfa} />
        </>
      )}
    </>
  )
}
