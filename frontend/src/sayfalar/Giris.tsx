import { useState, type FormEvent } from 'react'
import { Link, Navigate } from 'react-router-dom'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { HesapSayfasi } from '../bilesenler/HesapSayfasi'
import { useOturum } from '../oturum'
import type { GirisYaniti } from '../tipler'
import { useIslem } from '../useIslem'

export function Giris() {
  const { kullanici, setKullanici } = useOturum()
  const [eposta, setEposta] = useState('')
  const [sifre, setSifre] = useState('')
  const [jeton, setJeton] = useState<string | null>(null)
  const [kod, setKod] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  if (kullanici) {
    return <Navigate to="/" replace />
  }

  function girisYap(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      const yanit = await api.gonder<GirisYaniti>('/hesap/giris', { eposta, sifre })

      if (yanit.kodGerekli) {
        setKod('')
        setJeton(yanit.jeton)
      } else {
        setKullanici(yanit.kullanici)
      }
    })
  }

  function koduGonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      const yanit = await api.gonder<GirisYaniti>('/hesap/giris/kod', { jeton, kod })
      setKullanici(yanit.kullanici)
    })
  }

  if (jeton) {
    return (
      <HesapSayfasi baslik="Giriş kodunu girin">
        <p>
          <strong>{eposta}</strong> adresine 6 haneli bir kod gönderdik. Kod 10 dakika geçerlidir.
        </p>
        <form key="kod" onSubmit={koduGonder} noValidate>
          {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
          <Alan
            etiket="Giriş kodu"
            inputMode="numeric"
            autoComplete="one-time-code"
            maxLength={6}
            autoFocus
            value={kod}
            onChange={(olay) => setKod(olay.target.value)}
            hata={hata?.alanlar.kod}
          />
          <button type="submit" disabled={bekliyor}>
            {bekliyor ? 'Kontrol ediliyor…' : 'Girişi tamamla'}
          </button>
          <button type="button" className="baglanti" onClick={() => setJeton(null)}>
            Geri dön
          </button>
        </form>
      </HesapSayfasi>
    )
  }

  return (
    <HesapSayfasi baslik="Giriş yap">
      <form key="giris" onSubmit={girisYap} noValidate>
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
          autoComplete="current-password"
          value={sifre}
          onChange={(olay) => setSifre(olay.target.value)}
          hata={hata?.alanlar.sifre}
        />
        <button type="submit" disabled={bekliyor}>
          {bekliyor ? 'Giriş yapılıyor…' : 'Giriş yap'}
        </button>
      </form>
      <p>
        <Link to="/sifremi-unuttum">Şifremi unuttum</Link>
      </p>
      <p>
        Hesabınız yok mu? <Link to="/kayit">Öğrenci hesabı açın</Link>
      </p>
    </HesapSayfasi>
  )
}
