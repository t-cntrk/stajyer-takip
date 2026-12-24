import { useState } from 'react'
import { api } from '../api'
import type { MesajYaniti } from '../tipler'
import { useIslem } from '../useIslem'
import { Bildirim } from './Bildirim'

export function DogrulamaUyarisi({ eposta }: { eposta: string }) {
  const [gonderildi, setGonderildi] = useState(false)
  const { bekliyor, hata, calistir } = useIslem()

  function yenidenGonder() {
    calistir(async () => {
      await api.gonder<MesajYaniti>('/hesap/dogrulama-yenile', { eposta })
      setGonderildi(true)
    })
  }

  if (gonderildi) {
    return <Bildirim tur="basari">Yeni bağlantı {eposta} adresine gönderildi.</Bildirim>
  }

  return (
    <Bildirim tur="bilgi">
      <p>Başvuru gönderebilmek için e-posta adresinizi doğrulayın. Bağlantıyı kayıt olduğunuzda gönderdik.</p>
      {hata && <p>{hata.message}</p>}
      <button type="button" className="ikincil" onClick={yenidenGonder} disabled={bekliyor}>
        Bağlantıyı yeniden gönder
      </button>
    </Bildirim>
  )
}
