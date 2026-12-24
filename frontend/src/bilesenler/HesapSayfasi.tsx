import type { ReactNode } from 'react'

type HesapSayfasiProps = {
  baslik: string
  children: ReactNode
}

export function HesapSayfasi({ baslik, children }: HesapSayfasiProps) {
  return (
    <main className="dar-sayfa">
      <p className="marka">Stajyer Takip</p>
      <h1>{baslik}</h1>
      {children}
    </main>
  )
}
