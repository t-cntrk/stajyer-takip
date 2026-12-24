import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { HesapSayfasi } from '../bilesenler/HesapSayfasi'
import type { MesajYaniti } from '../tipler'
import { useIslem } from '../useIslem'

export function SifremiUnuttum() {
  const [eposta, setEposta] = useState('')
  const [mesaj, setMesaj] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      const yanit = await api.gonder<MesajYaniti>('/hesap/sifre-sifirlama-iste', { eposta })
      setMesaj(yanit.mesaj)
    })
  }

  return (
    <HesapSayfasi baslik="Şifremi unuttum">
      {mesaj ? (
        <Bildirim tur="basari">{mesaj}</Bildirim>
      ) : (
        <form onSubmit={gonder} noValidate>
          <p>E-posta adresinizi yazın, yeni şifre belirlemeniz için bir bağlantı gönderelim.</p>
          {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
          <Alan
            etiket="E-posta"
            type="email"
            autoComplete="email"
            value={eposta}
            onChange={(olay) => setEposta(olay.target.value)}
            hata={hata?.alanlar.eposta}
          />
          <button type="submit" disabled={bekliyor}>
            {bekliyor ? 'Gönderiliyor…' : 'Bağlantı gönder'}
          </button>
        </form>
      )}
      <p>
        <Link to="/giris">Giriş sayfasına dön</Link>
      </p>
    </HesapSayfasi>
  )
}
