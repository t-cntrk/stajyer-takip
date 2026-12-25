import { IkiAdimliAyari } from '../bilesenler/IkiAdimliAyari'
import { rolAdlari } from '../etiketler'
import { useOturum } from '../oturum'

export function Hesabim() {
  const { kullanici } = useOturum()

  if (!kullanici) {
    return null
  }

  return (
    <>
      <h1>Hesabım</h1>
      <p>{rolAdlari[kullanici.rol]} olarak giriş yaptınız.</p>
      {(kullanici.rol === 'IkYetkilisi' || kullanici.rol === 'Yonetici') && <IkiAdimliAyari kullanici={kullanici} />}
    </>
  )
}
