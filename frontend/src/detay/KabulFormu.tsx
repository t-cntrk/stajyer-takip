import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { isGunuHesapla } from '../basvuru/kurallar'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { tarihYaz } from '../etiketler'
import type { BasvuruYaniti } from '../tipler'
import { useIslem } from '../useIslem'
import { FormDugmeleri, type IslemFormuProps } from './FormDugmeleri'

type KabulFormuProps = IslemFormuProps & { egiticiler: Record<string, string> }

export function KabulFormu({ basvuru, egiticiler, tamamla, vazgec }: KabulFormuProps) {
  const { ozet } = basvuru
  const [baslangic, setBaslangic] = useState(ozet.enErkenBaslangic)
  const [bitis, setBitis] = useState(ozet.enGecBitis)
  const [isGunu, setIsGunu] = useState(String(ozet.istenenIsGunu))
  const [egiticiId, setEgiticiId] = useState('')
  const [sapmaNedeni, setSapmaNedeni] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  const tarihlerDolu = baslangic !== '' && bitis !== ''
  const aralikDisinda = tarihlerDolu && (baslangic < ozet.enErkenBaslangic || bitis > ozet.enGecBitis)

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      tamamla(
        await api.gonder<BasvuruYaniti>(`/basvurular/${ozet.id}/kabul`, {
          kesinBaslangic: baslangic || null,
          kesinBitis: bitis || null,
          kesinIsGunu: Number(isGunu) || null,
          egiticiId: egiticiId ? Number(egiticiId) : null,
          tarihSapmaNedeni: aralikDisinda ? sapmaNedeni : null,
        }),
      )
    })
  }

  return (
    <form onSubmit={gonder} noValidate>
      <h3>Başvuruyu kabul et</h3>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <Alan
        etiket="Kesin başlangıç"
        type="date"
        value={baslangic}
        onChange={(olay) => setBaslangic(olay.target.value)}
        hata={hata?.alanlar.kesinBaslangic}
      />
      <Alan
        etiket="Kesin bitiş"
        type="date"
        value={bitis}
        onChange={(olay) => setBitis(olay.target.value)}
        hata={hata?.alanlar.kesinBitis}
      />
      {aralikDisinda && (
        <>
          <Bildirim tur="bilgi">
            Tarihler öğrencinin verdiği aralığın dışında: {tarihYaz(ozet.enErkenBaslangic)} –{' '}
            {tarihYaz(ozet.enGecBitis)}. Devam etmek için nedenini yazın.
          </Bildirim>
          <Alan
            etiket="Aralık dışına çıkma nedeni"
            maxLength={500}
            value={sapmaNedeni}
            onChange={(olay) => setSapmaNedeni(olay.target.value)}
            hata={hata?.alanlar.tarihSapmaNedeni}
          />
        </>
      )}
      <Alan
        etiket="İş günü sayısı"
        inputMode="numeric"
        value={isGunu}
        onChange={(olay) => setIsGunu(olay.target.value)}
        hata={hata?.alanlar.kesinIsGunu}
        ipucu={tarihlerDolu ? `Seçilen tarihler arasında ${isGunuHesapla(baslangic, bitis)} iş günü var` : undefined}
      />
      <SecimAlani
        etiket="Eğitici personel"
        secenekler={egiticiler}
        value={egiticiId}
        onChange={(olay) => setEgiticiId(olay.target.value)}
        hata={hata?.alanlar.egiticiId}
      />
      <FormDugmeleri bekliyor={bekliyor} vazgec={vazgec} />
    </form>
  )
}
