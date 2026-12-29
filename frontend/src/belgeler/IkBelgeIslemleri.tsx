import { useState, type FormEvent } from 'react'
import { api, ApiHatasi } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import type { Belge, BelgeDurumu } from '../tipler'
import { useIslem } from '../useIslem'
import { DosyaYukle } from './DosyaYukle'

type IkBelgeIslemleriProps = {
  belge: Belge
  yenile: () => Promise<void>
}

export function IkBelgeIslemleri({ belge, yenile }: IkBelgeIslemleriProps) {
  const [nedenIstenen, setNedenIstenen] = useState<BelgeDurumu | null>(null)
  const [neden, setNeden] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  const firmaBelgesi = belge.yon === 'FirmadanOgrenciye'

  function gonder(yol: string, govde?: unknown) {
    calistir(async () => {
      await api.gonder(`/belgeler/${belge.id}/${yol}`, govde)
      setNedenIstenen(null)
      setNeden('')
      await yenile()
    })
  }

  function nedenleGonder(olay: FormEvent) {
    olay.preventDefault()

    if (!neden.trim()) {
      calistir(() => Promise.reject(new ApiHatasi(400, 'Nedenini yazmalısınız.')))
      return
    }

    gonder('degerlendir', { durum: nedenIstenen, aciklama: neden })
  }

  if (nedenIstenen) {
    return (
      <form onSubmit={nedenleGonder} noValidate>
        <Alan
          etiket={nedenIstenen === 'Muaf' ? 'Neden muaf tutuluyor?' : 'Neyin düzeltilmesi gerekiyor?'}
          maxLength={500}
          value={neden}
          onChange={(olay) => setNeden(olay.target.value)}
          hata={hata?.message}
          ipucu="Öğrenci bu açıklamayı görür"
        />
        <div className="islem-dugmeleri">
          <button type="submit" disabled={bekliyor}>
            {nedenIstenen === 'Muaf' ? 'Muaf tut' : 'Düzeltme iste'}
          </button>
          <button type="button" className="ikincil" onClick={() => setNedenIstenen(null)} disabled={bekliyor}>
            Vazgeç
          </button>
        </div>
      </form>
    )
  }

  return (
    <>
      {firmaBelgesi && (
        <DosyaYukle yol={`/belgeler/${belge.id}/dosya`} kabulEdilenTurler={belge.kabulEdilenTurler} yenile={yenile} />
      )}
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <div className="islem-dugmeleri">
        {belge.sablonVar && belge.durum !== 'Yuklendi' && (
          <button type="button" className="ikincil" onClick={() => gonder('pdf')} disabled={bekliyor}>
            PDF oluştur
          </button>
        )}
        {firmaBelgesi && belge.surumler.length > 0 && belge.durum !== 'Yuklendi' && (
          <button type="button" onClick={() => gonder('gonder')} disabled={bekliyor}>
            {belge.gonderimZamani ? 'Öğrenciye yeniden gönder' : 'Öğrenciye gönder'}
          </button>
        )}
        {belge.durum === 'Yuklendi' && (
          <>
            <button type="button" onClick={() => gonder('degerlendir', { durum: 'Onaylandi' })} disabled={bekliyor}>
              Onayla
            </button>
            <button
              type="button"
              className="ikincil"
              onClick={() => setNedenIstenen('DuzeltmeIstendi')}
              disabled={bekliyor}
            >
              Düzeltme iste
            </button>
          </>
        )}
        <button type="button" className="ikincil" onClick={() => setNedenIstenen('Muaf')} disabled={bekliyor}>
          Muaf tut
        </button>
      </div>
    </>
  )
}
