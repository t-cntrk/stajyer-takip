import type { ReactNode } from 'react'
import { stajTuruAdlari, tarihYaz, zamanYaz } from '../etiketler'
import type { BasvuruYaniti } from '../tipler'

function Bilgi({ ad, children }: { ad: string; children: ReactNode }) {
  return (
    <div>
      <dt>{ad}</dt>
      <dd>{children}</dd>
    </div>
  )
}

function OgrenciBilgileri({ basvuru }: { basvuru: BasvuruYaniti }) {
  return (
    <dl>
      <Bilgi ad="Ad soyad">{basvuru.adSoyad}</Bilgi>
      {basvuru.tcKimlikNo && <Bilgi ad="T.C. kimlik no">{basvuru.tcKimlikNo}</Bilgi>}
      <Bilgi ad="Doğum tarihi">{tarihYaz(basvuru.dogumTarihi)}</Bilgi>
      <Bilgi ad="Telefon">{basvuru.telefon}</Bilgi>
      <Bilgi ad="E-posta">{basvuru.eposta}</Bilgi>
      <Bilgi ad="Adres">{basvuru.adres}</Bilgi>
      <Bilgi ad="Üniversite">
        {basvuru.universite}, {basvuru.fakulte}
      </Bilgi>
      <Bilgi ad="Bölüm ve sınıf">
        {basvuru.bolum}, {basvuru.sinif}. sınıf
      </Bilgi>
      <Bilgi ad="Öğrenci numarası">{basvuru.ogrenciNo}</Bilgi>
      <Bilgi ad="Genel not ortalaması">{basvuru.genelNotOrtalamasi.toLocaleString('tr-TR')}</Bilgi>
    </dl>
  )
}

export function BasvuruBilgileri({ basvuru }: { basvuru: BasvuruYaniti }) {
  const { ozet, kabul, mulakat } = basvuru

  return (
    <>
      <section className="panel">
        <h2>Staj</h2>
        <dl>
          <Bilgi ad="Staj türü">{stajTuruAdlari[ozet.stajTuru]}</Bilgi>
          <Bilgi ad="İstenen süre">{ozet.istenenIsGunu} iş günü</Bilgi>
          <Bilgi ad="Esnek tarih aralığı">
            {tarihYaz(ozet.enErkenBaslangic)} – {tarihYaz(ozet.enGecBitis)}
          </Bilgi>
          <Bilgi ad="Tercih edilen birim">{basvuru.tercihEdilenBirim}</Bilgi>
          <Bilgi ad="Öğrencinin notu">{basvuru.ogrenciNotu ?? 'Yok'}</Bilgi>
          {mulakat && (
            <Bilgi ad="Mülakat">
              {zamanYaz(mulakat.zaman)}, {mulakat.yer}
            </Bilgi>
          )}
          {kabul && (
            <>
              <Bilgi ad="Kesin tarihler">
                {tarihYaz(kabul.kesinBaslangic)} – {tarihYaz(kabul.kesinBitis)}, {kabul.kesinIsGunu} iş günü
              </Bilgi>
              <Bilgi ad="Eğitici personel">{kabul.egitici}</Bilgi>
            </>
          )}
          {kabul?.tarihSapmaNedeni && <Bilgi ad="Aralık dışı tarih nedeni">{kabul.tarihSapmaNedeni}</Bilgi>}
        </dl>
      </section>
      <section className="panel">
        <h2>Öğrenci</h2>
        {basvuru.veriSilinmeZamani ? (
          <p>Öğrencinin kişisel verileri ve dosyaları {tarihYaz(basvuru.veriSilinmeZamani)} tarihinde silindi.</p>
        ) : (
          <OgrenciBilgileri basvuru={basvuru} />
        )}
      </section>
      {basvuru.dosyalar.length > 0 && (
        <section className="panel">
          <h2>Dosyalar</h2>
          <ul>
            {basvuru.dosyalar.map((dosya) => (
              <li key={dosya.id}>
                <a href={`/api/basvurular/${ozet.id}/dosyalar/${dosya.id}`}>{dosya.ad}</a>
              </li>
            ))}
          </ul>
        </section>
      )}
    </>
  )
}
