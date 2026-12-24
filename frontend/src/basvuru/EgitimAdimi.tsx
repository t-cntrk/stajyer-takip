import { Alan } from '../bilesenler/Alan'
import { SecimAlani } from '../bilesenler/SecimAlani'
import type { AdimProps } from './form'

const siniflar = { 1: '1. sınıf', 2: '2. sınıf', 3: '3. sınıf', 4: '4. sınıf', 5: '5. sınıf', 6: '6. sınıf' }

export function EgitimAdimi({ form, hatalar, degistir }: AdimProps) {
  return (
    <>
      <Alan
        etiket="Üniversite"
        maxLength={150}
        value={form.universite}
        onChange={(olay) => degistir('universite', olay.target.value)}
        hata={hatalar.universite}
      />
      <Alan
        etiket="Fakülte"
        maxLength={150}
        value={form.fakulte}
        onChange={(olay) => degistir('fakulte', olay.target.value)}
        hata={hatalar.fakulte}
      />
      <Alan
        etiket="Bölüm"
        maxLength={150}
        value={form.bolum}
        onChange={(olay) => degistir('bolum', olay.target.value)}
        hata={hatalar.bolum}
      />
      <SecimAlani
        etiket="Sınıf"
        secenekler={siniflar}
        value={form.sinif}
        onChange={(olay) => degistir('sinif', olay.target.value)}
        hata={hatalar.sinif}
      />
      <Alan
        etiket="Öğrenci numarası"
        maxLength={30}
        value={form.ogrenciNo}
        onChange={(olay) => degistir('ogrenciNo', olay.target.value)}
        hata={hatalar.ogrenciNo}
      />
      <Alan
        etiket="Genel not ortalaması"
        inputMode="decimal"
        value={form.genelNotOrtalamasi}
        onChange={(olay) => degistir('genelNotOrtalamasi', olay.target.value)}
        hata={hatalar.genelNotOrtalamasi}
        ipucu="4'lük sistemde, örneğin 3,25"
      />
    </>
  )
}
