import { IkiAdimliAyari } from '../bilesenler/IkiAdimliAyari'
import { rolAdlari } from '../etiketler'
import { useOturum } from '../oturum'
import { Basvurularim } from './Basvurularim'

export function AnaSayfa() {
  const { kullanici } = useOturum()

  if (!kullanici) {
    return null
  }

  if (kullanici.rol === 'Ogrenci') {
    return <Basvurularim kullanici={kullanici} />
  }

  return (
    <>
      <h1>Hesabım</h1>
      <p>{rolAdlari[kullanici.rol]} olarak giriş yaptınız.</p>
      {kullanici.rol !== 'EgiticiPersonel' && <IkiAdimliAyari kullanici={kullanici} />}
    </>
  )
}
