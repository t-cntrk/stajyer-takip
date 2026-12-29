import { Navigate, Route, Routes } from 'react-router-dom'
import { KorumaliSayfa } from './bilesenler/KorumaliSayfa'
import { BasvuruFormu } from './basvuru/BasvuruFormu'
import { BasvuruDetayi } from './detay/BasvuruDetayi'
import { AnaSayfa } from './sayfalar/AnaSayfa'
import { EpostaDogrula } from './sayfalar/EpostaDogrula'
import { Giris } from './sayfalar/Giris'
import { Hesabim } from './sayfalar/Hesabim'
import { Kayit } from './sayfalar/Kayit'
import { SifremiUnuttum } from './sayfalar/SifremiUnuttum'
import { SifreSifirla } from './sayfalar/SifreSifirla'
import { BelgeTurleri } from './yonetim/BelgeTurleri'
import { DenetimKayitlari } from './yonetim/DenetimKayitlari'
import { Kullanicilar } from './yonetim/Kullanicilar'

export function App() {
  return (
    <Routes>
      <Route path="/giris" element={<Giris />} />
      <Route path="/kayit" element={<Kayit />} />
      <Route path="/eposta-dogrula" element={<EpostaDogrula />} />
      <Route path="/sifremi-unuttum" element={<SifremiUnuttum />} />
      <Route path="/sifre-sifirla" element={<SifreSifirla />} />
      <Route element={<KorumaliSayfa />}>
        <Route path="/" element={<AnaSayfa />} />
        <Route path="/basvuru" element={<BasvuruFormu />} />
        <Route path="/basvurular/:id" element={<BasvuruDetayi />} />
        <Route path="/kullanicilar" element={<Kullanicilar />} />
        <Route path="/belge-turleri" element={<BelgeTurleri />} />
        <Route path="/denetim" element={<DenetimKayitlari />} />
        <Route path="/hesabim" element={<Hesabim />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
