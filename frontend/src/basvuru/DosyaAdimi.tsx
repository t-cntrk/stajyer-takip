import type { ChangeEvent } from 'react'
import { Alan } from '../bilesenler/Alan'

type DosyaAdimiProps = {
  dosyalar: File[]
  hata?: string
  degistir: (dosyalar: File[]) => void
}

export function DosyaAdimi({ dosyalar, hata, degistir }: DosyaAdimiProps) {
  function ekle(olay: ChangeEvent<HTMLInputElement>) {
    degistir([...dosyalar, ...(olay.target.files ?? [])])
    olay.target.value = ''
  }

  return (
    <>
      <Alan
        etiket="Özgeçmiş veya ek dosya seçin"
        type="file"
        multiple
        accept=".pdf,.jpg,.jpeg,.png"
        onChange={ekle}
        hata={hata}
        ipucu="PDF, JPG veya PNG. En fazla 3 dosya, dosya başına 10 MB"
      />
      {dosyalar.map((dosya, sira) => (
        <p key={sira} className="dosya">
          {dosya.name}
          <button
            type="button"
            className="ikincil"
            aria-label={`${dosya.name} dosyasını kaldır`}
            onClick={() => degistir(dosyalar.filter((_, digerSira) => digerSira !== sira))}
          >
            Kaldır
          </button>
        </p>
      ))}
    </>
  )
}
