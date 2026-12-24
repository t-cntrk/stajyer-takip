import type { ReactNode } from 'react'

type AlanCercevesiProps = {
  id: string
  etiket: string
  hata?: string
  ipucu?: string
  children: ReactNode
}

export function AlanCercevesi({ id, etiket, hata, ipucu, children }: AlanCercevesiProps) {
  const aciklama = hata ?? ipucu

  return (
    <div className="alan">
      <label htmlFor={id}>{etiket}</label>
      {children}
      {aciklama && (
        <p id={`${id}-aciklama`} className={hata ? 'alan-hatasi' : 'alan-ipucu'}>
          {aciklama}
        </p>
      )}
    </div>
  )
}
