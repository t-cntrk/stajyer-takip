import { api } from '../api'
import { useOturum } from '../oturum'
import type { Kullanici } from '../tipler'
import { useIslem } from '../useIslem'
import { Bildirim } from './Bildirim'

export function IkiAdimliAyari({ kullanici }: { kullanici: Kullanici }) {
  const { setKullanici } = useOturum()
  const { bekliyor, hata, calistir } = useIslem()
  const acik = kullanici.ikiAdimliDogrulama

  function degistir() {
    calistir(async () => {
      await api.guncelle('/hesap/iki-adimli-dogrulama', { acik: !acik })
      setKullanici({ ...kullanici, ikiAdimliDogrulama: !acik })
    })
  }

  return (
    <section className="panel">
      <h2>İki adımlı doğrulama {acik ? 'açık' : 'kapalı'}</h2>
      <p>Açık olduğunda, girişte şifrenize ek olarak e-postanıza gelen 6 haneli kod istenir.</p>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      <button type="button" className="ikincil" onClick={degistir} disabled={bekliyor}>
        {acik ? 'Kapat' : 'Aç'}
      </button>
    </section>
  )
}
