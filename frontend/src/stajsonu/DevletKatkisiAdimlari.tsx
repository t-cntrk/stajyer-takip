import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import type { Belge, DevletKatkisi } from '../tipler'
import { DosyaYukle } from '../belgeler/DosyaYukle'
import { useIslem } from '../useIslem'

type DevletKatkisiAdimlariProps = {
  basvuruId: number
  belge: Belge
  katki: DevletKatkisi
  yenile: () => Promise<void>
}

function sonrakiAdim(katki: DevletKatkisi) {
  if (!katki.firmaImzaTarihi) {
    return { kod: 'FirmaImzaladi', dugme: 'Firma yetkilisi imzaladı', tarih: 'İmza tarihi' }
  }

  if (!katki.ogrenciyeVerilmeTarihi) {
    return { kod: 'OgrenciyeVerildi', dugme: 'Öğrenciye verildi', tarih: 'Verilme tarihi' }
  }

  return { kod: 'OkulaTeslimEdildi', dugme: 'Okula teslim edildi', tarih: 'Teslim tarihi' }
}

export function DevletKatkisiAdimlari({ basvuruId, belge, katki, yenile }: DevletKatkisiAdimlariProps) {
  const [tarih, setTarih] = useState('')
  const [teslimEden, setTeslimEden] = useState('')
  const [alindiBelgesi, setAlindiBelgesi] = useState<File | null>(null)
  const { bekliyor, hata, calistir } = useIslem()

  const adim = sonrakiAdim(katki)
  const okulaTeslim = adim.kod === 'OkulaTeslimEdildi'

  function pdfOlustur() {
    calistir(async () => {
      await api.gonder(`/belgeler/${belge.id}/pdf`)
      await yenile()
    })
  }

  function kaydet(olay: FormEvent) {
    olay.preventDefault()

    const veri = new FormData()
    veri.append('adim', adim.kod)
    veri.append('tarih', tarih)

    if (okulaTeslim) {
      veri.append('teslimEden', teslimEden)
    }

    if (alindiBelgesi) {
      veri.append('alindiBelgesi', alindiBelgesi)
    }

    calistir(async () => {
      await api.gonder(`/basvurular/${basvuruId}/devlet-katkisi/adim`, veri)
      setTarih('')
      await yenile()
    })
  }

  return (
    <>
      {!katki.ogrenciyeVerilmeTarihi && (
        <>
          <DosyaYukle
            yol={`/belgeler/${belge.id}/dosya`}
            kabulEdilenTurler={belge.kabulEdilenTurler}
            yenile={yenile}
          />
          {!katki.firmaImzaTarihi && belge.sablonVar && (
            <button type="button" className="ikincil" onClick={pdfOlustur} disabled={bekliyor}>
              PDF oluştur
            </button>
          )}
        </>
      )}
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      {belge.surumler.length > 0 && (
        <form onSubmit={kaydet} noValidate>
          <Alan
            etiket={adim.tarih}
            type="date"
            value={tarih}
            onChange={(olay) => setTarih(olay.target.value)}
            hata={hata?.alanlar.tarih}
          />
          {okulaTeslim && (
            <>
              <Alan
                etiket="Teslim eden kişi"
                maxLength={100}
                value={teslimEden}
                onChange={(olay) => setTeslimEden(olay.target.value)}
                hata={hata?.alanlar.teslimEden}
              />
              <Alan
                etiket="Teslim alındı belgesi (isteğe bağlı)"
                type="file"
                accept=".pdf,.jpg,.jpeg,.png"
                onChange={(olay) => setAlindiBelgesi(olay.target.files?.[0] ?? null)}
              />
            </>
          )}
          <button type="submit" disabled={bekliyor}>
            {adim.dugme}
          </button>
        </form>
      )}
    </>
  )
}
