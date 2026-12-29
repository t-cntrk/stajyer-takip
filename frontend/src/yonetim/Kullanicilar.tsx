import { useEffect, useState } from 'react'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { Sayfalama } from '../bilesenler/Sayfalama'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { personelRolleri, rolAdlari } from '../etiketler'
import { useOturum } from '../oturum'
import type { Kullanici, Rol, Sayfa } from '../tipler'
import { useIslem } from '../useIslem'
import { PersonelFormu } from './PersonelFormu'

export function Kullanicilar() {
  const { kullanici: ben } = useOturum()
  const [rol, setRol] = useState('')
  const [sayfa, setSayfa] = useState(1)
  const [sonuc, setSonuc] = useState<Sayfa<Kullanici> | null>(null)
  const [yuklemeHatasi, setYuklemeHatasi] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  function yenile() {
    return api
      .getir<Sayfa<Kullanici>>(`/kullanicilar?sayfa=${sayfa}${rol && `&rol=${rol}`}`)
      .then(setSonuc)
      .catch((yakalanan: ApiHatasi) => setYuklemeHatasi(yakalanan.message))
  }

  useEffect(() => {
    yenile()
  }, [rol, sayfa])

  function rolDegistir(kisi: Kullanici, yeniRol: Rol) {
    if (!window.confirm(`${kisi.eposta} kullanıcısının rolü "${rolAdlari[yeniRol]}" yapılsın mı?`)) {
      return
    }

    calistir(async () => {
      await api.guncelle(`/kullanicilar/${kisi.id}/rol`, { rol: yeniRol })
      await yenile()
    })
  }

  return (
    <>
      <h1>Kullanıcılar</h1>
      <PersonelFormu tamamla={yenile} />
      <div className="filtreler">
        <SecimAlani
          etiket="Rol filtresi"
          bosSecenek="Hepsi"
          secenekler={rolAdlari}
          value={rol}
          onChange={(olay) => {
            setSayfa(1)
            setRol(olay.target.value)
          }}
        />
      </div>
      {yuklemeHatasi && <Bildirim tur="hata">{yuklemeHatasi}</Bildirim>}
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      {sonuc && (
        <>
          <div className="tablo-kutusu">
            <table>
              <thead>
                <tr>
                  <th>E-posta</th>
                  <th>Rol</th>
                  <th>E-posta doğrulandı</th>
                </tr>
              </thead>
              <tbody>
                {sonuc.kayitlar.map((kisi) => (
                  <tr key={kisi.id}>
                    <td>{kisi.eposta}</td>
                    <td>
                      {kisi.rol === 'Ogrenci' || kisi.id === ben?.id ? (
                        rolAdlari[kisi.rol]
                      ) : (
                        <select
                          aria-label={`${kisi.eposta} rolü`}
                          value={kisi.rol}
                          disabled={bekliyor}
                          onChange={(olay) => rolDegistir(kisi, olay.target.value as Rol)}
                        >
                          {Object.entries(personelRolleri).map(([deger, ad]) => (
                            <option key={deger} value={deger}>
                              {ad}
                            </option>
                          ))}
                        </select>
                      )}
                    </td>
                    <td>{kisi.epostaDogrulandi ? 'Evet' : 'Hayır'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Sayfalama sonuc={sonuc} birim="kullanıcı" sayfaDegistir={setSayfa} />
        </>
      )}
    </>
  )
}
