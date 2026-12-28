import { Link } from 'react-router-dom'
import { api } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { durumAdlari, sonrakiAsamalar, tarihYaz } from '../etiketler'
import type { BasvuruKarti } from '../tipler'
import { useIslem } from '../useIslem'

type KartProps = {
  kart: BasvuruKarti
  yenile: () => void
}

export function Kart({ kart, yenile }: KartProps) {
  const { bekliyor, hata, calistir } = useIslem()
  const sonraki = sonrakiAsamalar[kart.durum]

  function ilerlet() {
    if (!sonraki) {
      return
    }

    const onaylandi = window.confirm(
      `${kart.adSoyad} başvurusu "${durumAdlari[sonraki]}" durumuna geçirilsin mi? Öğrenciye e-posta gönderilir.`,
    )

    if (onaylandi) {
      calistir(async () => {
        await api.gonder(`/basvurular/${kart.id}/durum`, { yeniDurum: sonraki })
        yenile()
      })
    }
  }

  return (
    <article className="kart">
      <h3>
        <Link to={`/basvurular/${kart.id}`}>{kart.adSoyad}</Link>
      </h3>
      <p>{kart.bolum}</p>
      <p>
        {tarihYaz(kart.baslangic)} – {tarihYaz(kart.bitis)}, {kart.isGunu} iş günü
      </p>
      {kart.toplamBelge > 0 && (
        <p>
          Belgeler: {kart.tamamlananBelge}/{kart.toplamBelge}
        </p>
      )}
      {kart.sorumlu && <p>Sorumlu: {kart.sorumlu}</p>}
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      {sonraki === 'KabulEdildi' && (
        <Link to={`/basvurular/${kart.id}`} className="dugme">
          Değerlendir
        </Link>
      )}
      {sonraki && sonraki !== 'KabulEdildi' && (
        <button type="button" onClick={ilerlet} disabled={bekliyor}>
          {durumAdlari[sonraki]} →
        </button>
      )}
    </article>
  )
}
