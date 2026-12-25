import { useId, type SelectHTMLAttributes } from 'react'
import { AlanCercevesi } from './AlanCercevesi'

type SecimAlaniProps = SelectHTMLAttributes<HTMLSelectElement> & {
  etiket: string
  hata?: string
  bosSecenek?: string
  secenekler: Record<string, string>
}

export function SecimAlani({ etiket, hata, bosSecenek = 'Seçin', secenekler, ...ozellikler }: SecimAlaniProps) {
  const id = useId()

  return (
    <AlanCercevesi id={id} etiket={etiket} hata={hata}>
      <select
        id={id}
        aria-invalid={hata ? true : undefined}
        aria-describedby={hata ? `${id}-aciklama` : undefined}
        {...ozellikler}
      >
        <option value="">{bosSecenek}</option>
        {Object.entries(secenekler).map(([deger, ad]) => (
          <option key={deger} value={deger}>
            {ad}
          </option>
        ))}
      </select>
    </AlanCercevesi>
  )
}
