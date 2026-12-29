import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { FormDugmeleri } from '../detay/FormDugmeleri'
import type { Odeme } from '../tipler'
import { useIslem } from '../useIslem'

type OdemeFormuProps = {
  basvuruId: number
  odeme: Odeme | null
  tamamla: () => Promise<void>
  vazgec: () => void
}

export function OdemeFormu({ basvuruId, odeme, tamamla, vazgec }: OdemeFormuProps) {
  const [donem, setDonem] = useState(odeme?.donem ?? '')
  const [tutar, setTutar] = useState(odeme?.tutar.toString() ?? '')
  const [odemeTarihi, setOdemeTarihi] = useState(odeme?.odemeTarihi ?? '')
  const [dekont, setDekont] = useState<File | null>(null)
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    const veri = new FormData()
    veri.append('donem', donem)
    veri.append('tutar', tutar)
    veri.append('odemeTarihi', odemeTarihi)

    if (dekont) {
      veri.append('dekont', dekont)
    }

    calistir(async () => {
      if (odeme) {
        await api.guncelle(`/basvurular/${basvuruId}/odemeler/${odeme.id}`, veri)
      } else {
        await api.gonder(`/basvurular/${basvuruId}/odemeler`, veri)
      }

      await tamamla()
    })
  }

  return (
    <form onSubmit={gonder} noValidate>
      <h3>{odeme ? 'Ödemeyi düzenle' : 'Ödeme ekle'}</h3>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <Alan
        etiket="Dönem"
        type="month"
        value={donem}
        onChange={(olay) => setDonem(olay.target.value)}
        hata={hata?.alanlar.donem}
      />
      <Alan
        etiket="Tutar (TL)"
        type="number"
        min="0"
        step="0.01"
        value={tutar}
        onChange={(olay) => setTutar(olay.target.value)}
        hata={hata?.alanlar.tutar}
      />
      <Alan
        etiket="Ödeme tarihi"
        type="date"
        value={odemeTarihi}
        onChange={(olay) => setOdemeTarihi(olay.target.value)}
        hata={hata?.alanlar.odemeTarihi}
      />
      <Alan
        etiket={odeme?.dekontAdi ? 'Yeni dekont (boş bırakırsanız eskisi kalır)' : 'Dekont (isteğe bağlı)'}
        type="file"
        accept=".pdf,.jpg,.jpeg,.png"
        onChange={(olay) => setDekont(olay.target.files?.[0] ?? null)}
      />
      <FormDugmeleri bekliyor={bekliyor} vazgec={vazgec} />
    </form>
  )
}
