import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { HesapSayfasi } from '../bilesenler/HesapSayfasi'
import type { MesajYaniti } from '../tipler'
import { useIslem } from '../useIslem'

export function Kayit() {
  const [eposta, setEposta] = useState('')
  const [sifre, setSifre] = useState('')
  const [tamamlandi, setTamamlandi] = useState(false)
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      await api.gonder<MesajYaniti>('/hesap/kayit', { eposta, sifre })
      setTamamlandi(true)
    })
  }

  if (tamamlandi) {
    return (
      <HesapSayfasi baslik="E-postanızı kontrol edin">
        <p>
          <strong>{eposta}</strong> adresine bir doğrulama bağlantısı gönderdik. Bağlantı 24 saat geçerlidir.
        </p>
        <p>
          <Link to="/giris">Giriş sayfasına git</Link>
        </p>
      </HesapSayfasi>
    )
  }

  return (
    <HesapSayfasi baslik="Öğrenci hesabı aç">
      <form onSubmit={gonder} noValidate>
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        <Alan
          etiket="E-posta"
          type="email"
          autoComplete="email"
          value={eposta}
          onChange={(olay) => setEposta(olay.target.value)}
          hata={hata?.alanlar.eposta}
        />
        <Alan
          etiket="Şifre"
          type="password"
          autoComplete="new-password"
          value={sifre}
          onChange={(olay) => setSifre(olay.target.value)}
          hata={hata?.alanlar.sifre}
          ipucu="En az 8 karakter"
        />
        <button type="submit" disabled={bekliyor}>
          {bekliyor ? 'Hesap açılıyor…' : 'Hesap aç'}
        </button>
      </form>
      <p>
        Hesabınız var mı? <Link to="/giris">Giriş yapın</Link>
      </p>
    </HesapSayfasi>
  )
}
