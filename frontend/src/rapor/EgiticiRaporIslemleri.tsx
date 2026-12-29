import { useState, type FormEvent } from 'react'
import { api, ApiHatasi } from '../api'
import { DosyaYukle } from '../belgeler/DosyaYukle'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import type { Rapor } from '../tipler'
import { useIslem } from '../useIslem'

type RaporIslemleriProps = {
  rapor: Rapor
  yenile: () => Promise<void>
}

export function EgiticiRaporIslemleri({ rapor, yenile }: RaporIslemleriProps) {
  const [duzeltmeAcik, setDuzeltmeAcik] = useState(false)
  const [aciklama, setAciklama] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  if (rapor.durum !== 'EgiticiOnayinda') {
    return null
  }

  if (rapor.onayZamani) {
    return (
      <DosyaYukle
        etiket="İmzalı kopyayı yükleyin"
        yol={`/raporlar/${rapor.id}/dosya`}
        kabulEdilenTurler="pdf"
        yenile={yenile}
      />
    )
  }

  function degerlendir(onaylandi: boolean) {
    calistir(async () => {
      if (!onaylandi && !aciklama.trim()) {
        throw new ApiHatasi(400, 'Nedenini yazmalısınız.')
      }

      await api.gonder(`/raporlar/${rapor.id}/degerlendir`, { onaylandi, aciklama: onaylandi ? null : aciklama })
      await yenile()
    })
  }

  function duzeltmeIste(olay: FormEvent) {
    olay.preventDefault()
    degerlendir(false)
  }

  if (duzeltmeAcik) {
    return (
      <form onSubmit={duzeltmeIste} noValidate>
        <Alan
          etiket="Neyin düzeltilmesi gerekiyor?"
          maxLength={500}
          value={aciklama}
          onChange={(olay) => setAciklama(olay.target.value)}
          hata={hata?.message}
          ipucu="Öğrenci bu açıklamayı görür"
        />
        <div className="islem-dugmeleri">
          <button type="submit" disabled={bekliyor}>
            Düzeltme iste
          </button>
          <button type="button" className="ikincil" onClick={() => setDuzeltmeAcik(false)} disabled={bekliyor}>
            Vazgeç
          </button>
        </div>
      </form>
    )
  }

  return (
    <>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <div className="islem-dugmeleri">
        <button type="button" onClick={() => degerlendir(true)} disabled={bekliyor}>
          Onayla
        </button>
        <button type="button" className="ikincil" onClick={() => setDuzeltmeAcik(true)} disabled={bekliyor}>
          Düzeltme iste
        </button>
      </div>
    </>
  )
}
