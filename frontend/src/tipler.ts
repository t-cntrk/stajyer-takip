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

export type BasvuruYaniti = {
  ozet: BasvuruOzeti
}

export type KvkkYaniti = {
  surum: string
  metin: string
}
