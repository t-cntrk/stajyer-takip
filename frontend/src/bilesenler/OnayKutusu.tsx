type OnayKutusuProps = {
  etiket: string
  secili: boolean
  degistir: (secili: boolean) => void
}

export function OnayKutusu({ etiket, secili, degistir }: OnayKutusuProps) {
  return (
    <label className="onay">
      <input type="checkbox" checked={secili} onChange={(olay) => degistir(olay.target.checked)} />
      {etiket}
    </label>
  )
}
