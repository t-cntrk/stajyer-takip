import { Link, Navigate, Outlet } from 'react-router-dom'
import { api } from '../api'
import { rolAdlari } from '../etiketler'
import { useOturum } from '../oturum'
import { useIslem } from '../useIslem'
import { Bildirim } from './Bildirim'

export function KorumaliSayfa() {
  const { kullanici, yukleniyor, setKullanici } = useOturum()
  const { bekliyor, hata, calistir } = useIslem()

  if (yukleniyor) {
    return <p className="yukleniyor">Yükleniyor…</p>
  }

  if (!kullanici) {
    return <Navigate to="/giris" replace />
  }

  function cikisYap() {
    calistir(async () => {
      await api.gonder('/hesap/cikis')
      setKullanici(null)
    })
  }

  return (
    <>
      <header className="ust-cubuk">
        <Link to="/" className="marka">
          Stajyer Takip
        </Link>
        {kullanici.rol === 'Yonetici' && (
          <nav>
            <Link to="/kullanicilar">Kullanıcılar</Link>
            <Link to="/belge-turleri">Belge türleri</Link>
            <Link to="/denetim">Denetim kaydı</Link>
          </nav>
        )}
        <div className="ust-cubuk-kullanici">
          <p>
            {kullanici.rol === 'Ogrenci' ? kullanici.eposta : <Link to="/hesabim">{kullanici.eposta}</Link>}
            <span>{rolAdlari[kullanici.rol]}</span>
          </p>
          <button type="button" className="ikincil" onClick={cikisYap} disabled={bekliyor}>
            Çıkış yap
          </button>
        </div>
      </header>
      <main className="genis-sayfa">
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        <Outlet />
      </main>
    </>
  )
}
