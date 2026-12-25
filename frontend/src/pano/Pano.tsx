import { Bildirim } from '../bilesenler/Bildirim'
import { durumAdlari } from '../etiketler'
import type { BasvuruDurumu, BasvuruKarti, Sayfa } from '../tipler'
import { Kart } from './Kart'

const durumlar = Object.keys(durumAdlari) as BasvuruDurumu[]

type PanoProps = {
  sonuc: Sayfa<BasvuruKarti>
  yenile: () => void
}

export function Pano({ sonuc, yenile }: PanoProps) {
  return (
    <>
      {sonuc.toplam > sonuc.kayitlar.length && (
        <Bildirim tur="bilgi">
          {sonuc.toplam} başvurudan en yeni {sonuc.kayitlar.length} tanesi gösteriliyor. Diğerleri için filtreleyin veya
          listeye geçin.
        </Bildirim>
      )}
      <div className="pano">
        {durumlar.map((durum) => {
          const kartlar = sonuc.kayitlar.filter((kart) => kart.durum === durum)

          return (
            <section key={durum} className="sutun">
              <h2>
                {durumAdlari[durum]} ({kartlar.length})
              </h2>
              {kartlar.map((kart) => (
                <Kart key={kart.id} kart={kart} yenile={yenile} />
              ))}
            </section>
          )
        })}
      </div>
    </>
  )
}
