import type { BasvuruDurumu, BelgeDurumu, BelgeYonu, DenetimIslemi, RaporDurumu, Rol, StajTuru } from './tipler'

export const rolAdlari: Record<Rol, string> = {
  Ogrenci: 'Öğrenci',
  IkYetkilisi: 'İK yetkilisi',
  EgiticiPersonel: 'Eğitici personel',
  Yonetici: 'Yönetici',
}

export const personelRolleri = {
  IkYetkilisi: rolAdlari.IkYetkilisi,
  EgiticiPersonel: rolAdlari.EgiticiPersonel,
  Yonetici: rolAdlari.Yonetici,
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

export const raporDurumAdlari: Record<RaporDurumu, string> = {
  Bekleniyor: 'Bekleniyor',
  Yuklendi: 'Yüklendi',
  EgiticiOnayinda: 'Eğitici Onayında',
  Imzalandi: 'İmzalandı',
  OkulaTeslimEdildi: 'Okula Teslim Edildi',
}

export const denetimIslemAdlari: Record<DenetimIslemi, string> = {
  DurumGecisi: 'Durum geçişi',
  KesinTarih: 'Kesin tarih',
  BelgeOnayi: 'Belge onayı',
  BelgeDuzeltme: 'Düzeltme isteği',
  BelgeMuafiyeti: 'Belge muafiyeti',
  BelgeIndirme: 'Belge görüntüleme veya indirme',
  YetkiDegisikligi: 'Yetki değişikliği',
  OdemeDegisikligi: 'Ödeme değişikliği',
  VeriSilme: 'Veri silme',
}

export function tarihYaz(tarih: string) {
  return new Date(tarih).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })
}

export function donemYaz(donem: string) {
  return new Date(`${donem}-01`).toLocaleDateString('tr-TR', { month: 'long', year: 'numeric' })
}

export function tutarYaz(tutar: number) {
  return tutar.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' })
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
