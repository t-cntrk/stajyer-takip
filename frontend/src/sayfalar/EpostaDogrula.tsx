import { useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { api } from '../api'
import { Bildirim } from '../bilesenler/Bildirim'
import { HesapSayfasi } from '../bilesenler/HesapSayfasi'
import { useOturum } from '../oturum'
import type { MesajYaniti } from '../tipler'
import { useIslem } from '../useIslem'

export function EpostaDogrula() {
  const [parametreler] = useSearchParams()
  const { kullanici, setKullanici } = useOturum()
  const [tamamlandi, setTamamlandi] = useState(false)
  const { bekliyor, hata, calistir } = useIslem()

  function dogrula() {
    calistir(async () => {
      await api.gonder<MesajYaniti>('/hesap/eposta-dogrula', { jeton: parametreler.get('jeton') ?? '' })
      setTamamlandi(true)

      if (kullanici) {
        setKullanici(await api.getir('/hesap/ben'))
      }
    })
  }

  if (tamamlandi) {
    return (
      <HesapSayfasi baslik="E-posta adresiniz doğrulandı">
        <p>Artık staj başvurusu gönderebilirsiniz.</p>
        <p>
          <Link to="/">Devam et</Link>
        </p>
      </HesapSayfasi>
    )
  }

  return (
    <HesapSayfasi baslik="E-posta adresinizi doğrulayın">
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <p>Hesabınızı etkinleştirmek için aşağıdaki düğmeye basın.</p>
      <button type="button" onClick={dogrula} disabled={bekliyor}>
        {bekliyor ? 'Doğrulanıyor…' : 'Adresimi doğrula'}
      </button>
      <p>
        Bağlantının süresi dolduysa <Link to="/giris">giriş yapıp</Link> yenisini isteyebilirsiniz.
      </p>
    </HesapSayfasi>
  )
}
