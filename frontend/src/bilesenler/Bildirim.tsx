import type { ReactNode } from 'react'

type BildirimProps = {
  tur: 'hata' | 'basari' | 'bilgi'
  children: ReactNode
}

export function Bildirim({ tur, children }: BildirimProps) {
  return (
    <div className={`bildirim bildirim-${tur}`} role={tur === 'hata' ? 'alert' : 'status'}>
      {children}
    </div>
  )
}
