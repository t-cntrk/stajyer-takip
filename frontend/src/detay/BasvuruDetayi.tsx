import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api, type ApiHatasi } from '../api'
import { BelgeBolumu } from '../belgeler/BelgeBolumu'
import { Bildirim } from '../bilesenler/Bildirim'
import { durumAdlari } from '../etiketler'
import { useOturum } from '../oturum'
import type { BasvuruYaniti } from '../tipler'
import { BasvuruBilgileri } from './BasvuruBilgileri'
import { IkIslemleri } from './IkIslemleri'
import { ZamanCizelgesi } from './ZamanCizelgesi'

export function BasvuruDetayi() {
  const { id } = useParams()
  const { kullanici } = useOturum()
  const [basvuru, setBasvuru] = useState<BasvuruYaniti | null>(null)
  const [hata, setHata] = useState('')

  function yenile() {
    return api
      .getir<BasvuruYaniti>(`/basvurular/${id}`)
      .then(setBasvuru)
      .catch((yakalanan: ApiHatasi) => setHata(yakalanan.message))
  }

  useEffect(() => {
    yenile()
  }, [id])

  if (hata) {
    return <Bildirim tur="hata">{hata}</Bildirim>
  }

  if (!basvuru) {
    return <p>Yükleniyor…</p>
  }

  const ikMi = kullanici?.rol === 'IkYetkilisi'

  return (
    <>
      <p>
        <Link to="/">{ikMi ? 'Başvurulara dön' : 'Başvurularıma dön'}</Link>
      </p>
      <div className="sayfa-basligi">
        <h1>
          {ikMi ? basvuru.adSoyad : 'Başvurum'}, {basvuru.ozet.basvuruNo}
        </h1>
        <span className={`durum durum-${basvuru.ozet.durum}`}>{durumAdlari[basvuru.ozet.durum]}</span>
      </div>
      {ikMi && <IkIslemleri basvuru={basvuru} guncelle={setBasvuru} />}
      <BelgeBolumu basvuru={basvuru} ikMi={ikMi} yenile={yenile} />
      <BasvuruBilgileri basvuru={basvuru} />
      <ZamanCizelgesi gecmis={basvuru.gecmis} />
    </>
  )
}
