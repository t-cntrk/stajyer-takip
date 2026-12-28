import { Alan } from '../bilesenler/Alan'
import { OnayKutusu } from '../bilesenler/OnayKutusu'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { durumAdlari, stajTuruAdlari } from '../etiketler'
import type { Personel } from '../tipler'

export const bosFiltre = {
  arama: '',
  durum: '',
  stajTuru: '',
  bolum: '',
  baslangic: '',
  bitis: '',
  sorumluId: '',
  eksikBelge: '',
}

type Filtre = typeof bosFiltre

type FiltrelerProps = {
  filtre: Filtre
  ikYetkilileri: Personel[]
  degistir: (filtre: Filtre) => void
}

export function Filtreler({ filtre, ikYetkilileri, degistir }: FiltrelerProps) {
  const sorumlular = Object.fromEntries(ikYetkilileri.map((kisi) => [kisi.id, kisi.eposta]))

  return (
    <div className="filtreler">
      <Alan
        etiket="Ara"
        type="search"
        placeholder="Ad, başvuru no, e-posta"
        value={filtre.arama}
        onChange={(olay) => degistir({ ...filtre, arama: olay.target.value })}
      />
      <SecimAlani
        etiket="Durum"
        bosSecenek="Hepsi"
        secenekler={durumAdlari}
        value={filtre.durum}
        onChange={(olay) => degistir({ ...filtre, durum: olay.target.value })}
      />
      <SecimAlani
        etiket="Staj türü"
        bosSecenek="Hepsi"
        secenekler={stajTuruAdlari}
        value={filtre.stajTuru}
        onChange={(olay) => degistir({ ...filtre, stajTuru: olay.target.value })}
      />
      <Alan
        etiket="Bölüm"
        value={filtre.bolum}
        onChange={(olay) => degistir({ ...filtre, bolum: olay.target.value })}
      />
      <Alan
        etiket="Bu tarihten"
        type="date"
        value={filtre.baslangic}
        onChange={(olay) => degistir({ ...filtre, baslangic: olay.target.value })}
      />
      <Alan
        etiket="Bu tarihe"
        type="date"
        value={filtre.bitis}
        onChange={(olay) => degistir({ ...filtre, bitis: olay.target.value })}
      />
      <SecimAlani
        etiket="Sorumlu"
        bosSecenek="Hepsi"
        secenekler={sorumlular}
        value={filtre.sorumluId}
        onChange={(olay) => degistir({ ...filtre, sorumluId: olay.target.value })}
      />
      <OnayKutusu
        etiket="Eksik belgesi olanlar"
        secili={filtre.eksikBelge === 'true'}
        degistir={(secili) => degistir({ ...filtre, eksikBelge: secili ? 'true' : '' })}
      />
    </div>
  )
}
