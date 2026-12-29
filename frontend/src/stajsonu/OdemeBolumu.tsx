import { useState } from 'react'
import { api } from '../api'
import { DosyaYukle } from '../belgeler/DosyaYukle'
import { Bildirim } from '../bilesenler/Bildirim'
import { donemYaz, tarihYaz, tutarYaz } from '../etiketler'
import type { BasvuruYaniti, Odeme } from '../tipler'
import { useIslem } from '../useIslem'
import { OdemeFormu } from './OdemeFormu'

type OdemeBolumuProps = {
  basvuru: BasvuruYaniti
  yenile: () => Promise<void>
}

export function OdemeBolumu({ basvuru, yenile }: OdemeBolumuProps) {
  const [form, setForm] = useState<{ odeme: Odeme | null } | null>(null)
  const { bekliyor, hata, calistir } = useIslem()
  const { ozet, odemeler } = basvuru
  const eklenebilir = ozet.durum === 'StajDevamEdiyor' || ozet.durum === 'StajTamamlandi'

  if (!eklenebilir && odemeler.length === 0) {
    return null
  }

  function sil(odeme: Odeme) {
    if (!window.confirm(`${donemYaz(odeme.donem)} dönemi, ${tutarYaz(odeme.tutar)} tutarındaki ödeme silinsin mi?`)) {
      return
    }

    calistir(async () => {
      await api.sil(`/basvurular/${ozet.id}/odemeler/${odeme.id}`)
      setForm(null)
      await yenile()
    })
  }

  return (
    <section className="panel odemeler">
      <h2>Ödemeler</h2>
      {hata && <Bildirim tur="hata">{hata.message}</Bildirim>}
      {odemeler.length === 0 && <p>Kayıtlı ödeme yok.</p>}
      {odemeler.length > 0 && (
        <div className="tablo-kutusu">
          <table>
            <thead>
              <tr>
                <th>Dönem</th>
                <th>Tutar</th>
                <th>Ödeme tarihi</th>
                <th>Dekont</th>
                {eklenebilir && <th>İşlem</th>}
              </tr>
            </thead>
            <tbody>
              {odemeler.map((odeme) => (
                <tr key={odeme.id}>
                  <td>{donemYaz(odeme.donem)}</td>
                  <td>{tutarYaz(odeme.tutar)}</td>
                  <td>{tarihYaz(odeme.odemeTarihi)}</td>
                  <td>
                    {odeme.dekontAdi ? (
                      <a href={`/api/basvurular/${ozet.id}/odemeler/${odeme.id}/dekont`}>{odeme.dekontAdi}</a>
                    ) : (
                      <>
                        <span className="durum durum-DuzeltmeIstendi">Dekontsuz</span>
                        <DosyaYukle
                          etiket="Dekont yükle"
                          yol={`/basvurular/${ozet.id}/odemeler/${odeme.id}/dekont`}
                          kabulEdilenTurler="pdf,jpg,png"
                          yenile={yenile}
                        />
                      </>
                    )}
                  </td>
                  {eklenebilir && (
                    <td>
                      <div className="islem-dugmeleri">
                        <button type="button" className="ikincil" onClick={() => setForm({ odeme })} disabled={bekliyor}>
                          Düzenle
                        </button>
                        <button type="button" className="ikincil" onClick={() => sil(odeme)} disabled={bekliyor}>
                          Sil
                        </button>
                      </div>
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {eklenebilir && !form && (
        <button type="button" onClick={() => setForm({ odeme: null })}>
          Ödeme ekle
        </button>
      )}
      {eklenebilir && form && (
        <OdemeFormu
          key={form.odeme?.id ?? 'yeni'}
          basvuruId={ozet.id}
          odeme={form.odeme}
          tamamla={async () => {
            await yenile()
            setForm(null)
          }}
          vazgec={() => setForm(null)}
        />
      )}
    </section>
  )
}
