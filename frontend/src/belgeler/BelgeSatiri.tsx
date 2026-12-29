import { belgeDurumAdlari, tarihYaz, zamanYaz } from '../etiketler'
import { DevletKatkisiAdimlari } from '../stajsonu/DevletKatkisiAdimlari'
import type { BasvuruYaniti, Belge } from '../tipler'
import { DosyaYukle } from './DosyaYukle'
import { IkBelgeIslemleri } from './IkBelgeIslemleri'

type BelgeSatiriProps = {
  belge: Belge
  basvuru: BasvuruYaniti
  ikMi: boolean
  yenile: () => Promise<void>
}

export function BelgeSatiri({ belge, basvuru, ikMi, yenile }: BelgeSatiriProps) {
  const tamam = belge.durum === 'Onaylandi' || belge.durum === 'Muaf'
  const firmaBelgesi = belge.yon === 'FirmadanOgrenciye'
  const firmaHazirliyor = firmaBelgesi && !belge.gonderimZamani
  const katki = belge.devletKatkisi ? basvuru.devletKatkisi : null
  const imzaBekliyor = firmaBelgesi && !katki && !firmaHazirliyor && !tamam && belge.durum !== 'Yuklendi'

  return (
    <article className="belge">
      <div className="belge-baslik">
        <h3>
          {belge.ad}
          {!belge.zorunlu && !katki && ' (isteğe bağlı)'}
        </h3>
        <span className={`durum durum-${belge.durum}`}>{belgeDurumAdlari[belge.durum]}</span>
      </div>
      {belge.turAciklamasi && <p>{belge.turAciklamasi}</p>}
      {!tamam && belge.sonTarih && <p>Son teslim tarihi: {tarihYaz(belge.sonTarih)}</p>}
      {belge.aciklama && <p>Neden: {belge.aciklama}</p>}
      {!tamam && firmaHazirliyor && <p>{ikMi ? 'Öğrenciye henüz gönderilmedi.' : 'Firma bu belgeyi hazırlıyor.'}</p>}
      {imzaBekliyor && !ikMi && <p>Belgeyi indirin, imzalayın ve imzalı halini yükleyin.</p>}
      {katki?.firmaImzaTarihi && <p>Firma yetkilisi imzaladı: {tarihYaz(katki.firmaImzaTarihi)}</p>}
      {katki?.ogrenciyeVerilmeTarihi && <p>Öğrenciye verildi: {tarihYaz(katki.ogrenciyeVerilmeTarihi)}</p>}
      {katki?.okulaTeslimTarihi && (
        <p>
          Okula teslim edildi: {tarihYaz(katki.okulaTeslimTarihi)}, teslim eden {katki.teslimEden}
        </p>
      )}
      {belge.surumler.length > 0 && (
        <ul>
          {belge.surumler.map((surum) => (
            <li key={surum.id}>
              {surum.ad}, {surum.teslimAlindi ? 'teslim alındı belgesi' : surum.firmaYukledi ? 'firma' : 'öğrenci'}, {zamanYaz(surum.yuklenmeZamani)}{' '}
              <a href={`/api/belgeler/${belge.id}/surumler/${surum.id}?onizleme=true`} target="_blank" rel="noreferrer">
                Görüntüle
              </a>{' '}
              <a href={`/api/belgeler/${belge.id}/surumler/${surum.id}`}>İndir</a>
            </li>
          ))}
        </ul>
      )}
      {!tamam && ikMi && katki && (
        <DevletKatkisiAdimlari basvuruId={basvuru.ozet.id} belge={belge} katki={katki} yenile={yenile} />
      )}
      {!tamam && ikMi && !katki && <IkBelgeIslemleri belge={belge} yenile={yenile} />}
      {!tamam && !ikMi && !katki && !firmaHazirliyor && (
        <DosyaYukle yol={`/belgeler/${belge.id}/dosya`} kabulEdilenTurler={belge.kabulEdilenTurler} yenile={yenile} />
      )}
    </article>
  )
}
