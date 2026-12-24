import { Navigate, Route, Routes } from 'react-router-dom'
import { KorumaliSayfa } from './bilesenler/KorumaliSayfa'
import { BasvuruFormu } from './basvuru/BasvuruFormu'
import { AnaSayfa } from './sayfalar/AnaSayfa'
import { EpostaDogrula } from './sayfalar/EpostaDogrula'
import { Giris } from './sayfalar/Giris'
import { Kayit } from './sayfalar/Kayit'
import { SifremiUnuttum } from './sayfalar/SifremiUnuttum'
import { SifreSifirla } from './sayfalar/SifreSifirla'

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
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
