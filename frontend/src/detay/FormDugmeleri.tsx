import type { BasvuruYaniti } from '../tipler'

export type IslemFormuProps = {
  basvuru: BasvuruYaniti
  tamamla: (basvuru: BasvuruYaniti) => void
  vazgec: () => void
}

export function FormDugmeleri({ bekliyor, vazgec }: { bekliyor: boolean; vazgec: () => void }) {
  return (
    <div className="islem-dugmeleri">
      <button type="submit" disabled={bekliyor}>
        {bekliyor ? 'Kaydediliyor…' : 'Kaydet'}
      </button>
      <button type="button" className="ikincil" onClick={vazgec} disabled={bekliyor}>
        Vazgeç
      </button>
    </div>
  )
}
