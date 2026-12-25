import { useEffect, useState } from 'react'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import type { BasvuruKarti, Personel, Sayfa } from '../tipler'
import { bosFiltre, Filtreler } from './Filtreler'
import { Liste } from './Liste'
import { Pano } from './Pano'

const panoBoyutu = 200
const listeBoyutu = 20

export function Basvurular() {
  const [gorunum, setGorunum] = useState<'pano' | 'liste'>('pano')
  const [filtre, setFiltre] = useState(bosFiltre)
  const [sayfa, setSayfa] = useState(1)
  const [sonuc, setSonuc] = useState<Sayfa<BasvuruKarti> | null>(null)
  const [personel, setPersonel] = useState<Personel[]>([])
  const [hata, setHata] = useState('')
  const [yenileme, setYenileme] = useState(0)

  useEffect(() => {
    api
      .getir<Personel[]>('/basvurular/personel')
      .then(setPersonel)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }, [])

  useEffect(() => {
    let guncel = true
    const sorgu = new URLSearchParams({
      sayfa: String(sayfa),
      sayfaBoyutu: String(gorunum === 'pano' ? panoBoyutu : listeBoyutu),
    })

    Object.entries(filtre).forEach(([ad, deger]) => {
      if (deger) {
        sorgu.set(ad, deger)
      }
    })

    api
      .getir<Sayfa<BasvuruKarti>>(`/basvurular?${sorgu}`)
      .then((yanit) => {
        if (guncel) {
          setSonuc(yanit)
          setHata('')
        }
      })
      .catch((yakalanan: ApiHatasi) => {
        if (guncel) {
          setHata(yakalanan.message)
        }
      })

    return () => {
      guncel = false
    }
  }, [filtre, sayfa, gorunum, yenileme])

  function gorunumDegistir() {
    setSonuc(null)
    setSayfa(1)
    setGorunum(gorunum === 'pano' ? 'liste' : 'pano')
  }

  return (
    <>
      <div className="sayfa-basligi">
        <h1>Başvurular</h1>
        <button type="button" className="ikincil" onClick={gorunumDegistir}>
          {gorunum === 'pano' ? 'Liste olarak göster' : 'Pano olarak göster'}
        </button>
      </div>
      <Filtreler
        filtre={filtre}
        ikYetkilileri={personel.filter((kisi) => kisi.rol === 'IkYetkilisi')}
        degistir={(yeniFiltre) => {
          setSayfa(1)
          setFiltre(yeniFiltre)
        }}
      />
      {hata && <Bildirim tur="hata">{hata}</Bildirim>}
      {!hata && !sonuc && <p>Yükleniyor…</p>}
      {sonuc && gorunum === 'pano' && <Pano sonuc={sonuc} yenile={() => setYenileme(yenileme + 1)} />}
      {sonuc && gorunum === 'liste' && <Liste sonuc={sonuc} sayfaDegistir={setSayfa} />}
    </>
  )
}
