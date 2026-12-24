import { useId, type InputHTMLAttributes } from 'react'
import { AlanCercevesi } from './AlanCercevesi'

type AlanProps = InputHTMLAttributes<HTMLInputElement> & {
  etiket: string
  hata?: string
  ipucu?: string
}

export function Alan({ etiket, hata, ipucu, ...ozellikler }: AlanProps) {
  const id = useId()

  return (
    <AlanCercevesi id={id} etiket={etiket} hata={hata} ipucu={ipucu}>
      <input
        id={id}
        aria-invalid={hata ? true : undefined}
        aria-describedby={hata || ipucu ? `${id}-aciklama` : undefined}
        {...ozellikler}
      />
    </AlanCercevesi>
  )
}
