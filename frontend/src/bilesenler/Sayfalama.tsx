import type { Sayfa } from '../tipler'

type SayfalamaProps = {
  sonuc: Sayfa<unknown>
  birim: string
  sayfaDegistir: (sayfa: number) => void
}

export function Sayfalama({ sonuc, birim, sayfaDegistir }: SayfalamaProps) {
  const sayfaSayisi = Math.max(Math.ceil(sonuc.toplam / sonuc.sayfaBoyutu), 1)

  return (
    <div className="sayfalama">
      <button
        type="button"
        className="ikincil"
        disabled={sonuc.sayfa <= 1}
        onClick={() => sayfaDegistir(sonuc.sayfa - 1)}
      >
        Önceki
      </button>
      <p>
        Sayfa {sonuc.sayfa} / {sayfaSayisi}, toplam {sonuc.toplam} {birim}
      </p>
      <button
        type="button"
        className="ikincil"
        disabled={sonuc.sayfa >= sayfaSayisi}
        onClick={() => sayfaDegistir(sonuc.sayfa + 1)}
      >
        Sonraki
      </button>
    </div>
  )
}
