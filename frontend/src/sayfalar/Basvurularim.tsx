import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { DogrulamaUyarisi } from '../bilesenler/DogrulamaUyarisi'
import { durumAdlari, stajTuruAdlari, tarihYaz } from '../etiketler'
import type { BasvuruOzeti, Kullanici } from '../tipler'

const sonDurumlar = ['Reddedildi', 'OgrenciVazgecti', 'Kapandi']

export function Basvurularim({ kullanici }: { kullanici: Kullanici }) {
  const [basvurular, setBasvurular] = useState<BasvuruOzeti[] | null>(null)
  const [hata, setHata] = useState('')

  useEffect(() => {
    api
      .getir<BasvuruOzeti[]>('/basvurular/benim')
      .then(setBasvurular)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }, [])

  const basvurabilir =
    kullanici.epostaDogrulandi && basvurular?.every((basvuru) => sonDurumlar.includes(basvuru.durum))

  return (
    <>
      <h1>Başvurularım</h1>
      {!kullanici.epostaDogrulandi && <DogrulamaUyarisi eposta={kullanici.eposta} />}
      {hata && <Bildirim tur="hata">{hata}</Bildirim>}
      {!hata && !basvurular && <p>Yükleniyor…</p>}
      {basvurular?.length === 0 && <p>Henüz bir başvurunuz yok.</p>}
      {basvurabilir && (
        <p>
          <Link to="/basvuru" className="dugme">
            Staj başvurusu yap
          </Link>
        </p>
      )}
      {basvurular?.map((basvuru) => (
        <article key={basvuru.id} className="panel basvuru">
          <div className="basvuru-baslik">
            <h2>
              <Link to={`/basvurular/${basvuru.id}`}>{basvuru.basvuruNo}</Link>
            </h2>
            <span className={`durum durum-${basvuru.durum}`}>{durumAdlari[basvuru.durum]}</span>
          </div>
          <dl>
            <div>
              <dt>Staj</dt>
              <dd>
                {stajTuruAdlari[basvuru.stajTuru]}, {basvuru.istenenIsGunu} iş günü
              </dd>
            </div>
            <div>
              <dt>Tarih aralığı</dt>
              <dd>
                {tarihYaz(basvuru.enErkenBaslangic)} – {tarihYaz(basvuru.enGecBitis)}
              </dd>
            </div>
            <div>
              <dt>Gönderim</dt>
              <dd>{tarihYaz(basvuru.olusturulmaZamani)}</dd>
            </div>
          </dl>
        </article>
      ))}
    </>
  )
}
