export type Rol = 'Ogrenci' | 'IkYetkilisi' | 'EgiticiPersonel' | 'Yonetici'

export type Kullanici = {
  id: number
  eposta: string
  rol: Rol
  epostaDogrulandi: boolean
  ikiAdimliDogrulama: boolean
}

export type GirisYaniti = {
  kodGerekli: boolean
  jeton: string | null
  kullanici: Kullanici | null
}

export type MesajYaniti = {
  mesaj: string
}

export type StajTuru = 'Zorunlu' | 'Gonullu'

export type BasvuruDurumu =
  | 'BasvuruAlindi'
  | 'IncelemeyeAlindi'
  | 'MulakatYapildi'
  | 'KabulEdildi'
  | 'StajDevamEdiyor'
  | 'StajTamamlandi'
  | 'Kapandi'
  | 'Reddedildi'
  | 'OgrenciVazgecti'

export type BasvuruOzeti = {
  id: number
  basvuruNo: string
  durum: BasvuruDurumu
  stajTuru: StajTuru
  istenenIsGunu: number
  enErkenBaslangic: string
  enGecBitis: string
  olusturulmaZamani: string
}

export type DurumGecmisi = {
  oncekiDurum: BasvuruDurumu | null
  yeniDurum: BasvuruDurumu
  neden: string | null
  aciklama: string | null
  yapan: string | null
  zaman: string
}

export type BasvuruYaniti = {
  ozet: BasvuruOzeti
  adSoyad: string
  tcKimlikNo: string | null
  dogumTarihi: string
  telefon: string
  eposta: string
  adres: string
  universite: string
  fakulte: string
  bolum: string
  sinif: number
  ogrenciNo: string
  genelNotOrtalamasi: number
  tercihEdilenBirim: string
  ogrenciNotu: string | null
  dosyalar: { id: number; ad: string; boyut: number }[]
  kabul: {
    kesinBaslangic: string
    kesinBitis: string
    kesinIsGunu: number
    egitici: string | null
    tarihSapmaNedeni: string | null
  } | null
  mulakat: { zaman: string; yer: string } | null
  sorumluId: number | null
  gecmis: DurumGecmisi[]
  sonrakiDurumlar: BasvuruDurumu[]
}

export type BasvuruKarti = {
  id: number
  basvuruNo: string
  adSoyad: string
  universite: string
  bolum: string
  stajTuru: StajTuru
  durum: BasvuruDurumu
  isGunu: number
  baslangic: string
  bitis: string
  sorumlu: string | null
  olusturulmaZamani: string
}

export type Sayfa<T> = {
  toplam: number
  sayfa: number
  sayfaBoyutu: number
  kayitlar: T[]
}

export type Personel = {
  id: number
  eposta: string
  rol: Rol
}

export type DurumNedeni = {
  id: number
  durum: BasvuruDurumu
  ad: string
}

export type KvkkYaniti = {
  surum: string
  metin: string
}
