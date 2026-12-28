import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { MetinAlani } from '../bilesenler/MetinAlani'
import { OnayKutusu } from '../bilesenler/OnayKutusu'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { belgeYonuAdlari, stajTuruAdlari } from '../etiketler'
import type { BelgeTuru } from '../tipler'
import { useIslem } from '../useIslem'

type BelgeTuruFormuProps = {
  tur: BelgeTuru | null
  tamamla: () => Promise<void>
  vazgec: () => void
}

const dosyaTurleri = ['pdf', 'jpg', 'png']

const sablonAlanlari = [
  'FirmaAdi',
  'BasvuruNo',
  'AdSoyad',
  'TcKimlikNo',
  'DogumTarihi',
  'Universite',
  'Fakulte',
  'Bolum',
  'Sinif',
  'OgrenciNo',
  'StajTuru',
  'BaslangicTarihi',
  'BitisTarihi',
  'IsGunu',
  'Tarih',
]

export function BelgeTuruFormu({ tur, tamamla, vazgec }: BelgeTuruFormuProps) {
  const [ad, setAd] = useState(tur?.ad ?? '')
  const [aciklama, setAciklama] = useState(tur?.aciklama ?? '')
  const [yon, setYon] = useState<string>(tur?.yon ?? 'OgrencidenFirmaya')
  const [zorunlu, setZorunlu] = useState(tur?.zorunlu ?? true)
  const [stajTuru, setStajTuru] = useState<string>(tur?.gecerliStajTuru ?? '')
  const [turler, setTurler] = useState(tur?.kabulEdilenTurler.split(',') ?? dosyaTurleri)
  const [sablon, setSablon] = useState(tur?.sablon ?? '')
  const [sonTarihGunu, setSonTarihGunu] = useState(tur?.sonTarihGunu?.toString() ?? '')
  const [aktif, setAktif] = useState(tur?.aktif ?? true)
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    const govde = {
      ad,
      aciklama: aciklama || null,
      yon,
      zorunlu,
      gecerliStajTuru: stajTuru || null,
      kabulEdilenTurler: dosyaTurleri.filter((dosyaTuru) => turler.includes(dosyaTuru)).join(','),
      sablon: yon === 'FirmadanOgrenciye' ? sablon : null,
      sonTarihGunu: sonTarihGunu === '' ? null : Number(sonTarihGunu),
      aktif,
    }

    calistir(async () => {
      if (tur) {
        await api.guncelle(`/belge-turleri/${tur.id}`, govde)
      } else {
        await api.gonder('/belge-turleri', govde)
      }

      await tamamla()
    })
  }

  return (
    <form className="form-sayfasi" onSubmit={gonder} noValidate>
      <h1>{tur ? 'Belge türünü düzenle' : 'Belge türü ekle'}</h1>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <Alan
        etiket="Ad"
        maxLength={150}
        value={ad}
        onChange={(olay) => setAd(olay.target.value)}
        hata={hata?.alanlar.ad}
      />
      <Alan
        etiket="Açıklama (isteğe bağlı)"
        maxLength={500}
        value={aciklama}
        onChange={(olay) => setAciklama(olay.target.value)}
        hata={hata?.alanlar.aciklama}
      />
      <SecimAlani
        etiket="Yön"
        secenekler={belgeYonuAdlari}
        bosSecenek={null}
        value={yon}
        onChange={(olay) => setYon(olay.target.value)}
      />
      <SecimAlani
        etiket="Geçerli staj türü"
        bosSecenek="Her ikisi"
        secenekler={stajTuruAdlari}
        value={stajTuru}
        onChange={(olay) => setStajTuru(olay.target.value)}
      />
      <Alan
        etiket="Son teslim: staj başlangıcından kaç gün önce (isteğe bağlı)"
        type="number"
        min={0}
        max={365}
        value={sonTarihGunu}
        onChange={(olay) => setSonTarihGunu(olay.target.value)}
        hata={hata?.alanlar.sonTarihGunu}
      />
      {yon === 'FirmadanOgrenciye' && (
        <>
          <MetinAlani
            etiket="PDF şablonu (isteğe bağlı)"
            rows={12}
            maxLength={10000}
            value={sablon}
            onChange={(olay) => setSablon(olay.target.value)}
            hata={hata?.alanlar.sablon}
          />
          <p>Kullanabileceğiniz alanlar: {sablonAlanlari.map((alan) => `{${alan}}`).join(' ')}</p>
        </>
      )}
      <fieldset>
        <legend>Kabul edilen dosya türleri</legend>
        {dosyaTurleri.map((dosyaTuru) => (
          <OnayKutusu
            key={dosyaTuru}
            etiket={dosyaTuru.toUpperCase()}
            secili={turler.includes(dosyaTuru)}
            degistir={(secili) =>
              setTurler(secili ? [...turler, dosyaTuru] : turler.filter((diger) => diger !== dosyaTuru))
            }
          />
        ))}
        {hata?.alanlar.kabulEdilenTurler && <p className="alan-hatasi">{hata.alanlar.kabulEdilenTurler}</p>}
      </fieldset>
      <OnayKutusu etiket="Zorunlu" secili={zorunlu} degistir={setZorunlu} />
      <OnayKutusu etiket="Kullanımda" secili={aktif} degistir={setAktif} />
      <div className="form-dugmeleri">
        <button type="submit" disabled={bekliyor}>
          {bekliyor ? 'Kaydediliyor…' : 'Kaydet'}
        </button>
        <button type="button" className="ikincil" onClick={vazgec} disabled={bekliyor}>
          Vazgeç
        </button>
      </div>
    </form>
  )
}
