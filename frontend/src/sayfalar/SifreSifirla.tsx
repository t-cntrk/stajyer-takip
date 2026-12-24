import { useState, type FormEvent } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { api, ApiHatasi } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { HesapSayfasi } from '../bilesenler/HesapSayfasi'
import { useOturum } from '../oturum'
import type { MesajYaniti } from '../tipler'
import { useIslem } from '../useIslem'

export function SifreSifirla() {
  const [parametreler] = useSearchParams()
  const { setKullanici } = useOturum()
  const [yeniSifre, setYeniSifre] = useState('')
  const [tekrar, setTekrar] = useState('')
  const [tamamlandi, setTamamlandi] = useState(false)
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()

    calistir(async () => {
      if (yeniSifre !== tekrar) {
        throw new ApiHatasi(400, 'Lütfen işaretli alanları düzeltin.', { tekrar: 'Şifreler aynı değil.' })
      }

      await api.gonder<MesajYaniti>('/hesap/sifre-sifirla', { jeton: parametreler.get('jeton') ?? '', yeniSifre })
      setKullanici(null)
      setTamamlandi(true)
    })
  }

  if (tamamlandi) {
    return (
      <HesapSayfasi baslik="Şifreniz kaydedildi">
        <p>Yeni şifrenizle giriş yapabilirsiniz.</p>
        <p>
          <Link to="/giris">Giriş sayfasına git</Link>
        </p>
      </HesapSayfasi>
    )
  }

  return (
    <HesapSayfasi baslik="Yeni şifre belirleyin">
      <form onSubmit={gonder} noValidate>
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        <Alan
          etiket="Yeni şifre"
          type="password"
          autoComplete="new-password"
          value={yeniSifre}
          onChange={(olay) => setYeniSifre(olay.target.value)}
          hata={hata?.alanlar.yeniSifre}
          ipucu="En az 8 karakter"
        />
        <Alan
          etiket="Yeni şifre (tekrar)"
          type="password"
          autoComplete="new-password"
          value={tekrar}
          onChange={(olay) => setTekrar(olay.target.value)}
          hata={hata?.alanlar.tekrar}
        />
        <button type="submit" disabled={bekliyor}>
          {bekliyor ? 'Kaydediliyor…' : 'Şifreyi kaydet'}
        </button>
      </form>
    </HesapSayfasi>
  )
}
