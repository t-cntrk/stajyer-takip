import { useId, type InputHTMLAttributes } from 'react'

type AlanProps = InputHTMLAttributes<HTMLInputElement> & {
  etiket: string
  hata?: string
  ipucu?: string
}

export function Alan({ etiket, hata, ipucu, ...ozellikler }: AlanProps) {
  const id = useId()
  const aciklama = hata ?? ipucu

  return (
    <div className="alan">
      <label htmlFor={id}>{etiket}</label>
      <input
        id={id}
        aria-invalid={hata ? true : undefined}
        aria-describedby={aciklama ? `${id}-aciklama` : undefined}
        {...ozellikler}
      />
      {aciklama && (
        <p id={`${id}-aciklama`} className={hata ? 'alan-hatasi' : 'alan-ipucu'}>
          {aciklama}
        </p>
      )}
    </div>
  )
}
