import type { BasvuruDurumu, Rol, StajTuru } from './tipler'

export const rolAdlari: Record<Rol, string> = {
  Ogrenci: 'Öğrenci',
  IkYetkilisi: 'İK yetkilisi',
  EgiticiPersonel: 'Eğitici personel',
  Yonetici: 'Yönetici',
}

export const durumAdlari: Record<BasvuruDurumu, string> = {
  BasvuruAlindi: 'Başvuru Alındı',
  IncelemeyeAlindi: 'İncelemeye Alındı',
  MulakatYapildi: 'Mülakat Yapıldı',
  KabulEdildi: 'Kabul Edildi',
  StajDevamEdiyor: 'Staj Devam Ediyor',
  StajTamamlandi: 'Staj Tamamlandı',
  Kapandi: 'Kapandı',
  Reddedildi: 'Reddedildi',
  OgrenciVazgecti: 'Öğrenci Vazgeçti',
}

export const stajTuruAdlari: Record<StajTuru, string> = {
  Zorunlu: 'Zorunlu staj',
  Gonullu: 'Gönüllü staj',
}

export function tarihYaz(tarih: string) {
  return new Date(tarih).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })
}
