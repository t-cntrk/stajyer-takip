import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, Navigate } from 'react-router-dom'
import { api, ApiHatasi } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { useOturum } from '../oturum'
import type { BasvuruYaniti, KvkkYaniti } from '../tipler'
import { DosyaAdimi } from './DosyaAdimi'
import { EgitimAdimi } from './EgitimAdimi'
import { adimlar, bosForm, type Form, type Hatalar } from './form'
import { KisiselAdimi } from './KisiselAdimi'
import { adimiKontrolEt, dosyalariKontrolEt } from './kurallar'
import { OzetAdimi } from './OzetAdimi'
import { StajAdimi } from './StajAdimi'

export function BasvuruFormu() {
  const { kullanici } = useOturum()
  const [adim, setAdim] = useState(0)
  const [form, setForm] = useState(bosForm)
  const [dosyalar, setDosyalar] = useState<File[]>([])
  const [kvkk, setKvkk] = useState<KvkkYaniti | null>(null)
  const [kvkkOnay, setKvkkOnay] = useState(false)
  const [hatalar, setHatalar] = useState<Hatalar>({})
  const [genelHata, setGenelHata] = useState('')
  const [bekliyor, setBekliyor] = useState(false)
  const [basvuruNo, setBasvuruNo] = useState('')
  const baslik = useRef<HTMLHeadingElement>(null)

  const sonAdim = adim === adimlar.length - 1

  useEffect(() => {
    api
      .getir<KvkkYaniti>('/basvurular/kvkk-metni')
      .then(setKvkk)
      .catch((yakalanan: ApiHatasi) => setGenelHata(yakalanan.message))
  }, [])

  useEffect(() => {
    baslik.current?.focus()
  }, [adim])

  if (!kullanici?.epostaDogrulandi || kullanici.rol !== 'Ogrenci') {
    return <Navigate to="/" replace />
  }

  if (basvuruNo) {
    return (
      <>
        <h1>Başvurunuz alındı</h1>
        <p>
          Başvuru numaranız <strong>{basvuruNo}</strong>. {kullanici.eposta} adresine bir onay e-postası gönderdik.
        </p>
        <p>
          <Link to="/">Başvurularıma git</Link>
        </p>
      </>
    )
  }

  function degistir(alan: keyof Form, deger: string) {
    setForm({ ...form, [alan]: deger })
  }

  function dosyalariDegistir(yeniDosyalar: File[]) {
    const hata = dosyalariKontrolEt(yeniDosyalar)

    setHatalar(hata ? { dosyalar: hata } : {})

    if (!hata) {
      setDosyalar(yeniDosyalar)
    }
  }

  function geriGit() {
    setHatalar({})
    setGenelHata('')
    setAdim(adim - 1)
  }

  function ilerle(olay: FormEvent) {
    olay.preventDefault()

    const yeniHatalar = adimiKontrolEt(adim, form)

    if (sonAdim && !kvkkOnay) {
      yeniHatalar.kvkkOnay = 'Başvuruyu göndermek için metni onaylamanız gerekir.'
    }

    setHatalar(yeniHatalar)

    if (Object.keys(yeniHatalar).length > 0) {
      return
    }

    if (sonAdim) {
      gonder()
    } else {
      setAdim(adim + 1)
    }
  }

  async function gonder() {
    const veri = new FormData()

    Object.entries(form).forEach(([alan, deger]) => veri.append(alan, deger.trim()))
    veri.set('genelNotOrtalamasi', form.genelNotOrtalamasi.trim().replace(',', '.'))
    veri.append('kvkkOnay', 'true')
    veri.append('kvkkMetinSurumu', kvkk?.surum ?? '')
    dosyalar.forEach((dosya) => veri.append('dosyalar', dosya))

    setBekliyor(true)
    setGenelHata('')

    try {
      const yanit = await api.gonder<BasvuruYaniti>('/basvurular', veri)
      setBasvuruNo(yanit.ozet.basvuruNo)
    } catch (yakalanan) {
      hatayiGoster(yakalanan)
    } finally {
      setBekliyor(false)
    }
  }

  function hatayiGoster(yakalanan: unknown) {
    if (!(yakalanan instanceof ApiHatasi)) {
      setGenelHata('Beklenmeyen bir hata oluştu.')
      return
    }

    setGenelHata(yakalanan.message)
    setHatalar(yakalanan.alanlar)

    const hataliAdim = adimlar.findIndex((a) => a.alanlar.some((alan) => alan in yakalanan.alanlar))

    if (hataliAdim >= 0) {
      setAdim(hataliAdim)
    }
  }

  const adimProps = { form, hatalar, degistir }

  return (
    <div className="form-sayfasi">
      <h1>Staj başvurusu</h1>
      <p className="adim-bilgisi">
        Adım {adim + 1} / {adimlar.length}
      </p>
      <h2 ref={baslik} tabIndex={-1}>
        {adimlar[adim].baslik}
      </h2>
      {genelHata && <Bildirim tur="hata">{genelHata}</Bildirim>}
      <form onSubmit={ilerle} noValidate>
        {adim === 0 && <KisiselAdimi {...adimProps} eposta={kullanici.eposta} />}
        {adim === 1 && <EgitimAdimi {...adimProps} />}
        {adim === 2 && <StajAdimi {...adimProps} />}
        {adim === 3 && <DosyaAdimi dosyalar={dosyalar} hata={hatalar.dosyalar} degistir={dosyalariDegistir} />}
        {adim === 4 && (
          <OzetAdimi
            form={form}
            eposta={kullanici.eposta}
            dosyalar={dosyalar}
            kvkk={kvkk}
            onaylandi={kvkkOnay}
            onayDegistir={setKvkkOnay}
            hata={hatalar.kvkkOnay}
          />
        )}
        <div className="form-dugmeleri">
          {adim > 0 && (
            <button type="button" className="ikincil" onClick={geriGit} disabled={bekliyor}>
              Geri
            </button>
          )}
          <button type="submit" disabled={bekliyor || (sonAdim && !kvkk)}>
            {sonAdim ? (bekliyor ? 'Gönderiliyor…' : 'Başvuruyu gönder') : 'İleri'}
          </button>
        </div>
      </form>
    </div>
  )
}
