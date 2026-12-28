import { Link } from 'react-router-dom'
import { Sayfalama } from '../bilesenler/Sayfalama'
import { durumAdlari, stajTuruAdlari, tarihYaz } from '../etiketler'
import type { BasvuruKarti, Sayfa } from '../tipler'

type ListeProps = {
  sonuc: Sayfa<BasvuruKarti>
  sayfaDegistir: (sayfa: number) => void
}

export function Liste({ sonuc, sayfaDegistir }: ListeProps) {
  if (sonuc.toplam === 0) {
    return <p>Bu filtrelere uyan başvuru yok.</p>
  }

  return (
    <>
      <div className="tablo-kutusu">
        <table>
          <thead>
            <tr>
              <th>Başvuru no</th>
              <th>Ad soyad</th>
              <th>Bölüm</th>
              <th>Staj türü</th>
              <th>Tarihler</th>
              <th>Durum</th>
              <th>Belgeler</th>
              <th>Sorumlu</th>
            </tr>
          </thead>
          <tbody>
            {sonuc.kayitlar.map((kart) => (
              <tr key={kart.id}>
                <td>
                  <Link to={`/basvurular/${kart.id}`}>{kart.basvuruNo}</Link>
                </td>
                <td>{kart.adSoyad}</td>
                <td>{kart.bolum}</td>
                <td>{stajTuruAdlari[kart.stajTuru]}</td>
                <td>
                  {tarihYaz(kart.baslangic)} – {tarihYaz(kart.bitis)}
                </td>
                <td>{durumAdlari[kart.durum]}</td>
                <td>{kart.toplamBelge > 0 ? `${kart.tamamlananBelge}/${kart.toplamBelge}` : 'Yok'}</td>
                <td>{kart.sorumlu ?? 'Atanmadı'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Sayfalama sonuc={sonuc} birim="başvuru" sayfaDegistir={sayfaDegistir} />
    </>
  )
}
