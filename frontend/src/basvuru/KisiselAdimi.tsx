import { Alan } from '../bilesenler/Alan'
import { MetinAlani } from '../bilesenler/MetinAlani'
import type { AdimProps } from './form'

export function KisiselAdimi({ form, hatalar, degistir, eposta }: AdimProps & { eposta: string }) {
  return (
    <>
      <Alan
        etiket="Ad soyad"
        autoComplete="name"
        maxLength={100}
        value={form.adSoyad}
        onChange={(olay) => degistir('adSoyad', olay.target.value)}
        hata={hatalar.adSoyad}
      />
      <Alan
        etiket="T.C. kimlik no"
        inputMode="numeric"
        maxLength={11}
        value={form.tcKimlikNo}
        onChange={(olay) => degistir('tcKimlikNo', olay.target.value)}
        hata={hatalar.tcKimlikNo}
      />
      <Alan
        etiket="Doğum tarihi"
        type="date"
        value={form.dogumTarihi}
        onChange={(olay) => degistir('dogumTarihi', olay.target.value)}
        hata={hatalar.dogumTarihi}
      />
      <Alan
        etiket="Telefon"
        type="tel"
        autoComplete="tel"
        value={form.telefon}
        onChange={(olay) => degistir('telefon', olay.target.value)}
        hata={hatalar.telefon}
      />
      <Alan etiket="E-posta" value={eposta} disabled ipucu="Hesabınızın e-posta adresi kullanılır" />
      <MetinAlani
        etiket="Adres"
        autoComplete="street-address"
        maxLength={500}
        value={form.adres}
        onChange={(olay) => degistir('adres', olay.target.value)}
        hata={hatalar.adres}
      />
    </>
  )
}
