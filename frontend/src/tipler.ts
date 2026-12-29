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

export type BelgeDurumu = 'Bekleniyor' | 'Yuklendi' | 'Onaylandi' | 'DuzeltmeIstendi' | 'Muaf'

export type BelgeYonu = 'FirmadanOgrenciye' | 'OgrencidenFirmaya'

export type Belge = {
  id: number
  ad: string
  turAciklamasi: string | null
  yon: BelgeYonu
  zorunlu: boolean
  kabulEdilenTurler: string
  sablonVar: boolean
  devletKatkisi: boolean
  durum: BelgeDurumu
  sonTarih: string | null
  aciklama: string | null
  gonderimZamani: string | null
  surumler: {
    id: number
    ad: string
    boyut: number
    firmaYukledi: boolean
    teslimAlindi: boolean
    yuklenmeZamani: string
  }[]
}

export type BelgeTuru = {
  id: number
  ad: string
  aciklama: string | null
  yon: BelgeYonu
  zorunlu: boolean
  gecerliStajTuru: StajTuru | null
  kabulEdilenTurler: string
  sablon: string | null
  sonTarihGunu: number | null
  aktif: boolean
}

export type RaporDurumu = 'Bekleniyor' | 'Yuklendi' | 'EgiticiOnayinda' | 'Imzalandi' | 'OkulaTeslimEdildi'

export type Rapor = {
  id: number
  durum: RaporDurumu
  aciklama: string | null
  onaylayan: string | null
  onayZamani: string | null
  okulaTeslimTarihi: string | null
  dosyalar: { id: number; ad: string; imzali: boolean; yuklenmeZamani: string }[]
}

export type DevletKatkisi = {
  firmaImzaTarihi: string | null
  ogrenciyeVerilmeTarihi: string | null
  okulaTeslimTarihi: string | null
  teslimEden: string | null
}

export type Odeme = {
  id: number
  donem: string
  tutar: number
  odemeTarihi: string
  dekontAdi: string | null
}

export type Stajyer = {
  id: number
  basvuruNo: string
  adSoyad: string
  universite: string
  bolum: string
  durum: BasvuruDurumu
  baslangic: string
  bitis: string
  raporDurumu: RaporDurumu | null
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
  belgeler: Belge[]
  rapor: Rapor | null
  devletKatkisi: DevletKatkisi | null
  odemeler: Odeme[]
  gecmis: DurumGecmisi[]
  sonrakiDurumlar: BasvuruDurumu[]
  veriSilinmeZamani: string | null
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
  tamamlananBelge: number
  toplamBelge: number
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

export type DenetimIslemi =
  | 'DurumGecisi'
  | 'KesinTarih'
  | 'BelgeOnayi'
  | 'BelgeDuzeltme'
  | 'BelgeMuafiyeti'
  | 'BelgeIndirme'
  | 'YetkiDegisikligi'
  | 'OdemeDegisikligi'
  | 'VeriSilme'

export type DenetimKaydi = {
  id: number
  islem: DenetimIslemi
  nesne: string
  ayrinti: string | null
  yapanEposta: string
  zaman: string
}
