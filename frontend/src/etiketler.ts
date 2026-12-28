import type { BasvuruDurumu, BelgeDurumu, BelgeYonu, Rol, StajTuru } from './tipler'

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

export const sonrakiAsamalar: Partial<Record<BasvuruDurumu, BasvuruDurumu>> = {
  BasvuruAlindi: 'IncelemeyeAlindi',
  IncelemeyeAlindi: 'MulakatYapildi',
  MulakatYapildi: 'KabulEdildi',
  KabulEdildi: 'StajDevamEdiyor',
  StajDevamEdiyor: 'StajTamamlandi',
  StajTamamlandi: 'Kapandi',
}

export const stajTuruAdlari: Record<StajTuru, string> = {
  Zorunlu: 'Zorunlu staj',
  Gonullu: 'Gönüllü staj',
}

export const belgeDurumAdlari: Record<BelgeDurumu, string> = {
  Bekleniyor: 'Bekleniyor',
  Yuklendi: 'Yüklendi',
  Onaylandi: 'Onaylandı',
  DuzeltmeIstendi: 'Düzeltme İstendi',
  Muaf: 'Muaf',
}

export const belgeYonuAdlari: Record<BelgeYonu, string> = {
  FirmadanOgrenciye: 'Firmadan öğrenciye',
  OgrencidenFirmaya: 'Öğrenciden firmaya',
}

export function tarihYaz(tarih: string) {
  return new Date(tarih).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })
}

export function zamanYaz(zaman: string) {
  return new Date(zaman).toLocaleString('tr-TR', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}
