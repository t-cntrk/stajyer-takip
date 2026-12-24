export const bosForm = {
  adSoyad: '',
  tcKimlikNo: '',
  dogumTarihi: '',
  telefon: '',
  adres: '',
  universite: '',
  fakulte: '',
  bolum: '',
  sinif: '',
  ogrenciNo: '',
  genelNotOrtalamasi: '',
  stajTuru: '',
  istenenIsGunu: '',
  enErkenBaslangic: '',
  enGecBitis: '',
  tercihEdilenBirim: '',
  ogrenciNotu: '',
}

export type Form = typeof bosForm

export type Hatalar = Record<string, string>

export type AdimProps = {
  form: Form
  hatalar: Hatalar
  degistir: (alan: keyof Form, deger: string) => void
}

export type Adim = {
  baslik: string
  alanlar: string[]
}

export const adimlar: Adim[] = [
  { baslik: 'Kişisel bilgiler', alanlar: ['adSoyad', 'tcKimlikNo', 'dogumTarihi', 'telefon', 'adres'] },
  {
    baslik: 'Eğitim bilgileri',
    alanlar: ['universite', 'fakulte', 'bolum', 'sinif', 'ogrenciNo', 'genelNotOrtalamasi'],
  },
  {
    baslik: 'Staj bilgileri',
    alanlar: ['stajTuru', 'istenenIsGunu', 'enErkenBaslangic', 'enGecBitis', 'tercihEdilenBirim'],
  },
  { baslik: 'Özgeçmiş ve ek dosyalar', alanlar: ['dosyalar'] },
  { baslik: 'Özet ve onay', alanlar: ['kvkkOnay'] },
]
