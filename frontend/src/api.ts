export class ApiHatasi extends Error {
  durum: number
  alanlar: Record<string, string>

  constructor(durum: number, mesaj: string, alanlar: Record<string, string> = {}) {
    super(mesaj)
    this.durum = durum
    this.alanlar = alanlar
  }
}

type HataGovdesi = {
  title?: string
  errors?: Record<string, string[]>
}

const genelMesajlar: Record<number, string> = {
  401: 'Oturumunuz sona erdi. Lütfen yeniden giriş yapın.',
  403: 'Bu işlem için yetkiniz yok.',
}

function hataOlustur(durum: number, govde: HataGovdesi | null) {
  if (govde?.errors) {
    const alanlar = Object.fromEntries(
      Object.entries(govde.errors).map(([ad, mesajlar]) => [ad.charAt(0).toLowerCase() + ad.slice(1), mesajlar[0]]),
    )

    return new ApiHatasi(durum, 'Lütfen işaretli alanları düzeltin.', alanlar)
  }

  if (!govde?.title) {
    return new ApiHatasi(durum, 'Sunucuya ulaşılamadı. Lütfen biraz sonra tekrar deneyin.')
  }

  const standartBaslik = govde.title === 'Unauthorized' || govde.title === 'Forbidden'

  return new ApiHatasi(durum, standartBaslik ? genelMesajlar[durum] : govde.title)
}

async function istek<T>(metot: string, yol: string, govde?: unknown): Promise<T> {
  const secenekler: RequestInit = { method: metot }

  if (govde instanceof FormData) {
    secenekler.body = govde
  } else if (govde !== undefined) {
    secenekler.headers = { 'Content-Type': 'application/json' }
    secenekler.body = JSON.stringify(govde)
  }

  let yanit: Response

  try {
    yanit = await fetch(`/api${yol}`, secenekler)
  } catch {
    throw hataOlustur(0, null)
  }

  const veri = await yanit.json().catch(() => null)

  if (!yanit.ok) {
    throw hataOlustur(yanit.status, veri)
  }

  return veri as T
}

export const api = {
  getir: <T>(yol: string) => istek<T>('GET', yol),
  gonder: <T>(yol: string, govde?: unknown) => istek<T>('POST', yol, govde),
  guncelle: <T>(yol: string, govde: unknown) => istek<T>('PUT', yol, govde),
  sil: <T>(yol: string) => istek<T>('DELETE', yol),
}
