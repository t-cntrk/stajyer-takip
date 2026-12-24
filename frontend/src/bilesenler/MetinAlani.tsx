import { useId, type TextareaHTMLAttributes } from 'react'
import { AlanCercevesi } from './AlanCercevesi'

type MetinAlaniProps = TextareaHTMLAttributes<HTMLTextAreaElement> & {
  etiket: string
  hata?: string
}

export function MetinAlani({ etiket, hata, ...ozellikler }: MetinAlaniProps) {
  const id = useId()

  return (
    <AlanCercevesi id={id} etiket={etiket} hata={hata}>
      <textarea
        id={id}
        rows={3}
        aria-invalid={hata ? true : undefined}
        aria-describedby={hata ? `${id}-aciklama` : undefined}
        {...ozellikler}
      />
    </AlanCercevesi>
  )
}
