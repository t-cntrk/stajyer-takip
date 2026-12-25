import { useEffect, useState, type FormEvent } from 'react'
import { api, ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { MetinAlani } from '../bilesenler/MetinAlani'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { durumAdlari } from '../etiketler'
import type { BasvuruDurumu, BasvuruYaniti, DurumNedeni } from '../tipler'
import { useIslem } from '../useIslem'
import { FormDugmeleri, type IslemFormuProps } from './FormDugmeleri'

export function DurumFormu({ basvuru, yeniDurum, tamamla, vazgec }: IslemFormuProps & { yeniDurum: BasvuruDurumu }) {
  const [nedenler, setNedenler] = useState<DurumNedeni[]>([])
  const [nedenId, setNedenId] = useState('')
  const [aciklama, setAciklama] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  const nedenGerekli = yeniDurum === 'Reddedildi' || yeniDurum === 'OgrenciVazgecti'

  useEffect(() => {
    if (nedenGerekli) {
      calistir(async () => setNedenler(await api.getir<DurumNedeni[]>('/basvurular/durum-nedenleri')))
    }
  }, [nedenGerekli])

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      if (nedenGerekli && !nedenId) {
        throw new ApiHatasi(400, 'Lütfen işaretli alanları düzeltin.', { nedenId: 'Listeden bir neden seçin.' })
      }

      tamamla(
        await api.gonder<BasvuruYaniti>(`/basvurular/${basvuru.ozet.id}/durum`, {
          yeniDurum,
          nedenId: nedenId ? Number(nedenId) : null,
          aciklama,
        }),
      )
    })
  }

  const secenekler = Object.fromEntries(
    nedenler.filter((neden) => neden.durum === yeniDurum).map((neden) => [neden.id, neden.ad]),
  )

  return (
    <form onSubmit={gonder} noValidate>
      <h3>Yeni durum: {durumAdlari[yeniDurum]}</h3>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      {nedenGerekli && (
        <SecimAlani
          etiket="Neden"
          secenekler={secenekler}
          value={nedenId}
          onChange={(olay) => setNedenId(olay.target.value)}
          hata={hata?.alanlar.nedenId}
        />
      )}
      <MetinAlani
        etiket="Açıklama (isteğe bağlı, öğrenci görmez)"
        maxLength={1000}
        value={aciklama}
        onChange={(olay) => setAciklama(olay.target.value)}
        hata={hata?.alanlar.aciklama}
      />
      <FormDugmeleri bekliyor={bekliyor} vazgec={vazgec} />
    </form>
  )
}
