import type { ChangeEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import type { Belge } from '../tipler'
import { useIslem } from '../useIslem'

type DosyaYukleProps = {
  belge: Belge
  yenile: () => Promise<void>
}

export function DosyaYukle({ belge, yenile }: DosyaYukleProps) {
  const { bekliyor, hata, calistir } = useIslem()
  const turler = belge.kabulEdilenTurler.split(',')

  function yukle(olay: ChangeEvent<HTMLInputElement>) {
    const dosya = olay.target.files?.[0]
    olay.target.value = ''

    if (!dosya) {
      return
    }

    const veri = new FormData()
    veri.append('dosya', dosya)

    calistir(async () => {
      await api.gonder(`/belgeler/${belge.id}/dosya`, veri)
      await yenile()
    })
  }

  return (
    <Alan
      etiket={bekliyor ? 'Yükleniyor…' : 'Dosya yükle'}
      type="file"
      accept={turler.map((tur) => (tur === 'jpg' ? '.jpg,.jpeg' : `.${tur}`)).join(',')}
      onChange={yukle}
      disabled={bekliyor}
      hata={hata?.message}
      ipucu={`${turler.join(', ').toUpperCase()}. En fazla 10 MB`}
    />
  )
}
