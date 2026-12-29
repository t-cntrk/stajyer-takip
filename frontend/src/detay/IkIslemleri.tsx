import { useEffect, useState } from 'react'
import { api, type ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { OnayKutusu } from '../bilesenler/OnayKutusu'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { durumAdlari } from '../etiketler'
import type { BasvuruDurumu, BasvuruYaniti, Personel } from '../tipler'
import { useIslem } from '../useIslem'
import { DurumFormu } from './DurumFormu'
import { KabulFormu } from './KabulFormu'
import { MulakatFormu } from './MulakatFormu'

type IkIslemleriProps = {
  basvuru: BasvuruYaniti
  guncelle: (basvuru: BasvuruYaniti) => void
}

export function IkIslemleri({ basvuru, guncelle }: IkIslemleriProps) {
  const [personel, setPersonel] = useState<Personel[]>([])
  const [yuklemeHatasi, setYuklemeHatasi] = useState('')
  const [acikForm, setAcikForm] = useState<BasvuruDurumu | 'Mulakat' | null>(null)
  const { bekliyor, hata, calistir } = useIslem()

  useEffect(() => {
    api
      .getir<Personel[]>('/basvurular/personel')
      .then(setPersonel)
      .catch((yakalanan: ApiHatasi) => setYuklemeHatasi(yakalanan.message))
  }, [])

  function kisiler(rol: Personel['rol']) {
    return Object.fromEntries(personel.filter((kisi) => kisi.rol === rol).map((kisi) => [kisi.id, kisi.eposta]))
  }

  function sorumluDegistir(sorumluId: string) {
    calistir(async () => {
      guncelle(
        await api.guncelle<BasvuruYaniti>(`/basvurular/${basvuru.ozet.id}/sorumlu`, {
          sorumluId: sorumluId ? Number(sorumluId) : null,
        }),
      )
    })
  }

  function devletKatkisiDegistir(isaretli: boolean) {
    calistir(async () => {
      guncelle(await api.guncelle<BasvuruYaniti>(`/basvurular/${basvuru.ozet.id}/devlet-katkisi`, { isaretli }))
    })
  }

  function verileriSil() {
    const onaylandi = window.confirm(
      'Öğrencinin kişisel verileri ve yüklediği bütün dosyalar kalıcı olarak silinecek. Bu işlem geri alınamaz. Devam edilsin mi?',
    )

    if (onaylandi) {
      calistir(async () => {
        guncelle(await api.sil<BasvuruYaniti>(`/basvurular/${basvuru.ozet.id}/ogrenci-verileri`))
      })
    }
  }

  function tamamla(yeniBasvuru: BasvuruYaniti) {
    guncelle(yeniBasvuru)
    setAcikForm(null)
  }

  const katkiIsaretlenebilir = ['KabulEdildi', 'StajDevamEdiyor', 'StajTamamlandi'].includes(basvuru.ozet.durum)
  const formProps = { basvuru, tamamla, vazgec: () => setAcikForm(null) }

  return (
    <section className="panel">
      <h2>İşlemler</h2>
      {yuklemeHatasi && <Bildirim tur="hata">{yuklemeHatasi}</Bildirim>}
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <SecimAlani
        etiket="Sorumlu İK yetkilisi"
        bosSecenek="Atanmadı"
        secenekler={kisiler('IkYetkilisi')}
        value={basvuru.sorumluId ?? ''}
        disabled={bekliyor}
        onChange={(olay) => sorumluDegistir(olay.target.value)}
      />
      {katkiIsaretlenebilir && (
        <OnayKutusu
          etiket="Devlet katkısı talep ediliyor"
          secili={basvuru.devletKatkisi !== null}
          degistir={devletKatkisiDegistir}
        />
      )}
      {!acikForm && (
        <div className="islem-dugmeleri">
          {basvuru.ozet.durum === 'IncelemeyeAlindi' && (
            <button type="button" className="ikincil" onClick={() => setAcikForm('Mulakat')}>
              Mülakata davet et
            </button>
          )}
          {basvuru.sonrakiDurumlar.map((durum, sira) => (
            <button key={durum} type="button" className={sira > 0 ? 'ikincil' : ''} onClick={() => setAcikForm(durum)}>
              {durumAdlari[durum]}
            </button>
          ))}
        </div>
      )}
      {basvuru.sonrakiDurumlar.length === 0 && !basvuru.veriSilinmeZamani && (
        <button type="button" className="ikincil" onClick={verileriSil} disabled={bekliyor}>
          Öğrencinin kişisel verilerini sil
        </button>
      )}
      {acikForm === 'Mulakat' && <MulakatFormu {...formProps} />}
      {acikForm === 'KabulEdildi' && <KabulFormu {...formProps} egiticiler={kisiler('EgiticiPersonel')} />}
      {acikForm && acikForm !== 'Mulakat' && acikForm !== 'KabulEdildi' && (
        <DurumFormu {...formProps} yeniDurum={acikForm} />
      )}
    </section>
  )
}
