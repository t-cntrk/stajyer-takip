import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import type { Rapor } from '../tipler'
import { useIslem } from '../useIslem'

type RaporIslemleriProps = {
  rapor: Rapor
  yenile: () => Promise<void>
}

export function IkRaporIslemleri({ rapor, yenile }: RaporIslemleriProps) {
  const [tarih, setTarih] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(yol: string, govde?: unknown) {
    calistir(async () => {
      await api.gonder(`/raporlar/${rapor.id}/${yol}`, govde)
      await yenile()
    })
  }

  function teslimEt(olay: FormEvent) {
    olay.preventDefault()
    gonder('okula-teslim', { tarih: tarih || null })
  }

  if (rapor.durum === 'Yuklendi') {
    return (
      <>
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        <button type="button" onClick={() => gonder('egiticiye-gonder')} disabled={bekliyor}>
          Eğitici onayına gönder
        </button>
      </>
    )
  }

  if (rapor.durum === 'Imzalandi') {
    return (
      <form onSubmit={teslimEt} noValidate>
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        <Alan
          etiket="Okula teslim tarihi"
          type="date"
          value={tarih}
          onChange={(olay) => setTarih(olay.target.value)}
          hata={hata?.alanlar.tarih}
        />
        <button type="submit" disabled={bekliyor}>
          Okula teslim edildi
        </button>
      </form>
    )
  }

  return null
}
