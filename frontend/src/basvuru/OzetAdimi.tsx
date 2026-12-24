import { stajTuruAdlari, tarihYaz } from '../etiketler'
import type { KvkkYaniti, StajTuru } from '../tipler'
import type { Form } from './form'

type OzetAdimiProps = {
  form: Form
  eposta: string
  dosyalar: File[]
  kvkk: KvkkYaniti | null
  onaylandi: boolean
  onayDegistir: (onaylandi: boolean) => void
  hata?: string
}

export function OzetAdimi({ form, eposta, dosyalar, kvkk, onaylandi, onayDegistir, hata }: OzetAdimiProps) {
  const satirlar = [
    ['Ad soyad', form.adSoyad],
    ['T.C. kimlik no', form.tcKimlikNo],
    ['Doğum tarihi', tarihYaz(form.dogumTarihi)],
    ['Telefon', form.telefon],
    ['E-posta', eposta],
    ['Adres', form.adres],
    ['Üniversite', form.universite],
    ['Fakülte', form.fakulte],
    ['Bölüm ve sınıf', `${form.bolum}, ${form.sinif}. sınıf`],
    ['Öğrenci numarası', form.ogrenciNo],
    ['Genel not ortalaması', form.genelNotOrtalamasi],
    ['Staj', `${stajTuruAdlari[form.stajTuru as StajTuru]}, ${form.istenenIsGunu} iş günü`],
    ['Tarih aralığı', `${tarihYaz(form.enErkenBaslangic)} – ${tarihYaz(form.enGecBitis)}`],
    ['Tercih edilen birim', form.tercihEdilenBirim],
    ['Not', form.ogrenciNotu || 'Yok'],
    ['Dosyalar', dosyalar.map((dosya) => dosya.name).join(', ') || 'Yok'],
  ]

  return (
    <>
      <dl>
        {satirlar.map(([ad, deger]) => (
          <div key={ad}>
            <dt>{ad}</dt>
            <dd>{deger}</dd>
          </div>
        ))}
      </dl>
      <section className="panel">
        <h3>KVKK aydınlatma metni</h3>
        {kvkk ? kvkk.metin.split(/\r?\n\r?\n/).map((paragraf) => <p key={paragraf}>{paragraf}</p>) : <p>Yükleniyor…</p>}
      </section>
      <label className="onay">
        <input
          type="checkbox"
          checked={onaylandi}
          onChange={(olay) => onayDegistir(olay.target.checked)}
          aria-invalid={hata ? true : undefined}
          aria-describedby={hata ? 'kvkk-hatasi' : undefined}
        />
        KVKK aydınlatma metnini okudum ve onaylıyorum.
      </label>
      {hata && (
        <p id="kvkk-hatasi" className="alan-hatasi">
          {hata}
        </p>
      )}
    </>
  )
}
