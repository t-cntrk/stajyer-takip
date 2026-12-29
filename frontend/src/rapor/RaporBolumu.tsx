import { DosyaYukle } from '../belgeler/DosyaYukle'
import { raporDurumAdlari, tarihYaz, zamanYaz } from '../etiketler'
import type { Rapor, Rol } from '../tipler'
import { EgiticiRaporIslemleri } from './EgiticiRaporIslemleri'
import { IkRaporIslemleri } from './IkRaporIslemleri'

type RaporBolumuProps = {
  rapor: Rapor
  rol: Rol
  yenile: () => Promise<void>
}

export function RaporBolumu({ rapor, rol, yenile }: RaporBolumuProps) {
  const ogrenciYukleyebilir = rol === 'Ogrenci' && (rapor.durum === 'Bekleniyor' || rapor.durum === 'Yuklendi')

  return (
    <section className="panel rapor">
      <div className="belge-baslik">
        <h2>Staj raporu</h2>
        <span className={`durum durum-${rapor.durum}`}>{raporDurumAdlari[rapor.durum]}</span>
      </div>
      {rapor.aciklama && <p>Düzeltme istendi: {rapor.aciklama}</p>}
      {rapor.onayZamani && (
        <p>
          Onaylayan: {rapor.onaylayan}, {zamanYaz(rapor.onayZamani)}
        </p>
      )}
      {rapor.okulaTeslimTarihi && <p>Okula teslim tarihi: {tarihYaz(rapor.okulaTeslimTarihi)}</p>}
      {rapor.dosyalar.length > 0 && (
        <ul>
          {rapor.dosyalar.map((dosya) => (
            <li key={dosya.id}>
              {dosya.ad}, {dosya.imzali ? 'imzalı kopya' : 'öğrenci'}, {zamanYaz(dosya.yuklenmeZamani)}{' '}
              <a href={`/api/raporlar/${rapor.id}/dosyalar/${dosya.id}?onizleme=true`} target="_blank" rel="noreferrer">
                Görüntüle
              </a>{' '}
              <a href={`/api/raporlar/${rapor.id}/dosyalar/${dosya.id}`}>İndir</a>
            </li>
          ))}
        </ul>
      )}
      {ogrenciYukleyebilir && (
        <DosyaYukle
          etiket="Raporunuzu yükleyin"
          yol={`/raporlar/${rapor.id}/dosya`}
          kabulEdilenTurler="pdf"
          yenile={yenile}
        />
      )}
      {rol === 'IkYetkilisi' && <IkRaporIslemleri rapor={rapor} yenile={yenile} />}
      {rol === 'EgiticiPersonel' && <EgiticiRaporIslemleri rapor={rapor} yenile={yenile} />}
    </section>
  )
}
