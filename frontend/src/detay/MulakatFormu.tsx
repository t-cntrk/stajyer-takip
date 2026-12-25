import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import type { BasvuruYaniti } from '../tipler'
import { useIslem } from '../useIslem'
import { FormDugmeleri, type IslemFormuProps } from './FormDugmeleri'

export function MulakatFormu({ basvuru, tamamla, vazgec }: IslemFormuProps) {
  const [zaman, setZaman] = useState('')
  const [yer, setYer] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      tamamla(
        await api.gonder<BasvuruYaniti>(`/basvurular/${basvuru.ozet.id}/mulakat`, {
          zaman: zaman ? new Date(zaman).toISOString() : null,
          yer,
        }),
      )
    })
  }

  return (
    <form onSubmit={gonder} noValidate>
      <h3>Mülakata davet et</h3>
      <p>Öğrenciye tarih ve yer bilgisiyle bir e-posta gönderilir.</p>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <Alan
        etiket="Tarih ve saat"
        type="datetime-local"
        value={zaman}
        onChange={(olay) => setZaman(olay.target.value)}
        hata={hata?.alanlar.zaman}
      />
      <Alan
        etiket="Yer veya bağlantı"
        maxLength={300}
        value={yer}
        onChange={(olay) => setYer(olay.target.value)}
        hata={hata?.alanlar.yer}
      />
      <FormDugmeleri bekliyor={bekliyor} vazgec={vazgec} />
    </form>
  )
}
