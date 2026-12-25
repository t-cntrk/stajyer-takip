import { useOturum } from '../oturum'
import { Basvurular } from '../pano/Basvurular'
import { Basvurularim } from './Basvurularim'
import { Hesabim } from './Hesabim'

export function AnaSayfa() {
  const { kullanici } = useOturum()

  if (kullanici?.rol === 'Ogrenci') {
    return <Basvurularim kullanici={kullanici} />
  }

  if (kullanici?.rol === 'IkYetkilisi') {
    return <Basvurular />
  }

  return <Hesabim />
}
