import { Alan } from '../bilesenler/Alan'
import { MetinAlani } from '../bilesenler/MetinAlani'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { stajTuruAdlari } from '../etiketler'
import type { AdimProps } from './form'
import { bugun } from './kurallar'

export function StajAdimi({ form, hatalar, degistir }: AdimProps) {
  return (
    <>
      <SecimAlani
        etiket="Staj türü"
        secenekler={stajTuruAdlari}
        value={form.stajTuru}
        onChange={(olay) => degistir('stajTuru', olay.target.value)}
        hata={hatalar.stajTuru}
      />
      <p>Kesin tarih vermeniz gerekmez. Stajı yapabileceğiniz aralığı ve kaç iş günü istediğinizi yazın.</p>
      <Alan
        etiket="En erken başlangıç"
        type="date"
        min={bugun()}
        value={form.enErkenBaslangic}
        onChange={(olay) => degistir('enErkenBaslangic', olay.target.value)}
        hata={hatalar.enErkenBaslangic}
      />
      <Alan
        etiket="En geç bitiş"
        type="date"
        min={form.enErkenBaslangic || bugun()}
        value={form.enGecBitis}
        onChange={(olay) => degistir('enGecBitis', olay.target.value)}
        hata={hatalar.enGecBitis}
      />
      <Alan
        etiket="Staj süresi (iş günü)"
        inputMode="numeric"
        value={form.istenenIsGunu}
        onChange={(olay) => degistir('istenenIsGunu', olay.target.value)}
        hata={hatalar.istenenIsGunu}
        ipucu="Örneğin 20 veya 30, hafta sonları sayılmaz"
      />
      <Alan
        etiket="Tercih edilen birim veya alan"
        maxLength={150}
        value={form.tercihEdilenBirim}
        onChange={(olay) => degistir('tercihEdilenBirim', olay.target.value)}
        hata={hatalar.tercihEdilenBirim}
      />
      <MetinAlani
        etiket="Eklemek istediğiniz not (isteğe bağlı)"
        maxLength={1000}
        value={form.ogrenciNotu}
        onChange={(olay) => degistir('ogrenciNotu', olay.target.value)}
        hata={hatalar.ogrenciNotu}
      />
    </>
  )
}
