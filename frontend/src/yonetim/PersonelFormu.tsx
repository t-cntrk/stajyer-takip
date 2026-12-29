import { useState, type FormEvent } from 'react'
import { api } from '../api'
import { Alan } from '../bilesenler/Alan'
import { Bildirim } from '../bilesenler/Bildirim'
import { SecimAlani } from '../bilesenler/SecimAlani'
import { personelRolleri } from '../etiketler'
import { useIslem } from '../useIslem'

export function PersonelFormu({ tamamla }: { tamamla: () => void }) {
  const [eposta, setEposta] = useState('')
  const [rol, setRol] = useState('IkYetkilisi')
  const [eklenen, setEklenen] = useState('')
  const { bekliyor, hata, calistir } = useIslem()

  function gonder(olay: FormEvent) {
    olay.preventDefault()
    setEklenen('')

    calistir(async () => {
      await api.gonder('/kullanicilar', { eposta, rol })
      setEklenen(eposta)
      setEposta('')
      tamamla()
    })
  }

  return (
    <section className="panel">
      <h2>Personel ekle</h2>
      <p>Kişiye şifresini belirlemesi için bir e-posta gönderilir. Öğrenciler hesaplarını kendileri açar.</p>
      <form onSubmit={gonder} noValidate>
        {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
        {eklenen && <Bildirim tur="basari">{eklenen} eklendi, davet e-postası gönderildi.</Bildirim>}
        <Alan
          etiket="E-posta"
          type="email"
          value={eposta}
          onChange={(olay) => setEposta(olay.target.value)}
          hata={hata?.alanlar.eposta}
        />
        <SecimAlani
          etiket="Rol"
          bosSecenek={null}
          secenekler={personelRolleri}
          value={rol}
          onChange={(olay) => setRol(olay.target.value)}
        />
        <button type="submit" disabled={bekliyor}>
          {bekliyor ? 'Ekleniyor…' : 'Personel ekle'}
        </button>
      </form>
    </section>
  )
}
