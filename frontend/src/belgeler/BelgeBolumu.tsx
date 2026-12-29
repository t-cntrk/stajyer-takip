import type { BasvuruYaniti } from '../tipler'
import { BelgeSatiri } from './BelgeSatiri'

type BelgeBolumuProps = {
  basvuru: BasvuruYaniti
  ikMi: boolean
  yenile: () => Promise<void>
}

export function BelgeBolumu({ basvuru, ikMi, yenile }: BelgeBolumuProps) {
  const { belgeler } = basvuru

  if (belgeler.length === 0) {
    return null
  }

  const tamamlanan = belgeler.filter((belge) => belge.durum === 'Onaylandi' || belge.durum === 'Muaf').length

  return (
    <section className="panel">
      <h2>
        Belgeler, {tamamlanan}/{belgeler.length} tamam
      </h2>
      {belgeler.map((belge) => (
        <BelgeSatiri key={belge.id} belge={belge} basvuru={basvuru} ikMi={ikMi} yenile={yenile} />
      ))}
    </section>
  )
}
