import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { durumAdlari, raporDurumAdlari, tarihYaz } from '../etiketler'
import type { Stajyer } from '../tipler'

export function Stajyerlerim() {
  const [stajyerler, setStajyerler] = useState<Stajyer[] | null>(null)
  const [hata, setHata] = useState('')

  useEffect(() => {
    api
      .getir<Stajyer[]>('/basvurular/stajyerlerim')
      .then(setStajyerler)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }, [])

  return (
    <>
      <h1>Stajyerlerim</h1>
      {hata && <Bildirim tur="hata">{hata}</Bildirim>}
      {!hata && !stajyerler && <p>Yükleniyor…</p>}
      {stajyerler?.length === 0 && <p>Size atanmış bir stajyer yok.</p>}
      {stajyerler && stajyerler.length > 0 && (
        <div className="tablo-kutusu">
          <table>
            <thead>
              <tr>
                <th>Stajyer</th>
                <th>Okul</th>
                <th>Tarihler</th>
                <th>Durum</th>
                <th>Rapor</th>
              </tr>
            </thead>
            <tbody>
              {stajyerler.map((stajyer) => (
                <tr key={stajyer.id}>
                  <td>
                    <Link to={`/basvurular/${stajyer.id}`}>{stajyer.adSoyad}</Link>
                  </td>
                  <td>
                    {stajyer.universite}, {stajyer.bolum}
                  </td>
                  <td>
                    {tarihYaz(stajyer.baslangic)} – {tarihYaz(stajyer.bitis)}
                  </td>
                  <td>{durumAdlari[stajyer.durum]}</td>
                  <td>{stajyer.raporDurumu ? raporDurumAdlari[stajyer.raporDurumu] : 'Staj bitince'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}
