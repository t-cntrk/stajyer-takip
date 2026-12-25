import { durumAdlari, zamanYaz } from '../etiketler'
import type { DurumGecmisi } from '../tipler'

export function ZamanCizelgesi({ gecmis }: { gecmis: DurumGecmisi[] }) {
  if (gecmis.length === 0) {
    return null
  }

  return (
    <section className="panel">
      <h2>Durum geçmişi</h2>
      <ol className="cizelge">
        {gecmis.map((kayit) => (
          <li key={kayit.zaman}>
            <strong>{durumAdlari[kayit.yeniDurum]}</strong>
            <p>
              {zamanYaz(kayit.zaman)}
              {kayit.yapan && `, ${kayit.yapan}`}
            </p>
            {kayit.neden && <p>Neden: {kayit.neden}</p>}
            {kayit.aciklama && <p>Açıklama: {kayit.aciklama}</p>}
          </li>
        ))}
      </ol>
    </section>
  )
}
