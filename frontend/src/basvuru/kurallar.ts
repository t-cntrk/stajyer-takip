import { adimlar, type Form, type Hatalar } from './form'

const enFazlaDosya = 3
const enFazlaBoyut = 10 * 1024 * 1024
const birGun = 24 * 60 * 60 * 1000

export function bugun() {
  const tarih = new Date()
  const ay = String(tarih.getMonth() + 1).padStart(2, '0')
  const gun = String(tarih.getDate()).padStart(2, '0')

  return `${tarih.getFullYear()}-${ay}-${gun}`
}

export function isGunuHesapla(baslangic: string, bitis: string) {
  const ilkGun = new Date(baslangic)
  const gunSayisi = Math.max((new Date(bitis).getTime() - ilkGun.getTime()) / birGun + 1, 0)
  const tamHafta = Math.floor(gunSayisi / 7)
  let isGunu = tamHafta * 5

  for (let i = 0; i < gunSayisi % 7; i++) {
    const haftaninGunu = (ilkGun.getUTCDay() + i) % 7

    if (haftaninGunu !== 0 && haftaninGunu !== 6) {
      isGunu++
    }
  }

  return isGunu
}

function tcKimlikNoGecerliMi(metin: string) {
  if (!/^[1-9][0-9]{10}$/.test(metin)) {
    return false
  }

  const haneler = [...metin].map(Number)
  const tekler = haneler[0] + haneler[2] + haneler[4] + haneler[6] + haneler[8]
  const ciftler = haneler[1] + haneler[3] + haneler[5] + haneler[7]
  const ilkOnunToplami = haneler.slice(0, 10).reduce((toplam, hane) => toplam + hane, 0)

  return haneler[9] === (tekler * 7 - ciftler + 10) % 10 && haneler[10] === ilkOnunToplami % 10
}

function sayiAraliktaMi(metin: string, enAz: number, enCok: number) {
  const sayi = Number(metin.replace(',', '.'))

  return sayi >= enAz && sayi <= enCok
}

export function adimiKontrolEt(adim: number, form: Form): Hatalar {
  const hatalar: Hatalar = {}

  for (const alan of adimlar[adim].alanlar) {
    if (alan in form && !form[alan as keyof Form].trim()) {
      hatalar[alan] = 'Bu alan zorunludur.'
    }
  }

  function kural(alan: keyof Form, gecerli: boolean, mesaj: string) {
    if (adimlar[adim].alanlar.includes(alan) && !hatalar[alan] && !gecerli) {
      hatalar[alan] = mesaj
    }
  }

  kural('tcKimlikNo', tcKimlikNoGecerliMi(form.tcKimlikNo.trim()), 'T.C. kimlik no geçerli değil.')
  kural('dogumTarihi', form.dogumTarihi < bugun(), 'Doğum tarihi bugünden önce olmalıdır.')
  kural('telefon', /^\+?[0-9 ]{10,16}$/.test(form.telefon), 'Geçerli bir telefon numarası girin.')
  kural(
    'genelNotOrtalamasi',
    sayiAraliktaMi(form.genelNotOrtalamasi, 0, 4),
    'Genel not ortalaması 0 ile 4 arasında olmalıdır.',
  )
  kural(
    'istenenIsGunu',
    Number.isInteger(Number(form.istenenIsGunu)) && sayiAraliktaMi(form.istenenIsGunu, 1, 260),
    'Staj süresi 1 ile 260 iş günü arasında olmalıdır.',
  )
  kural('enErkenBaslangic', form.enErkenBaslangic >= bugun(), 'Başlangıç tarihi bugünden önce olamaz.')
  kural('enGecBitis', form.enGecBitis > form.enErkenBaslangic, 'Bitiş tarihi başlangıçtan sonra olmalıdır.')
  kural(
    'enGecBitis',
    new Date(form.enGecBitis).getTime() - new Date(form.enErkenBaslangic).getTime() <= 730 * birGun,
    'Tarih aralığı en fazla 2 yıl olabilir.',
  )

  if (Object.keys(hatalar).length === 0 && adimlar[adim].alanlar.includes('istenenIsGunu')) {
    const isGunu = isGunuHesapla(form.enErkenBaslangic, form.enGecBitis)

    kural(
      'istenenIsGunu',
      Number(form.istenenIsGunu) <= isGunu,
      `Seçtiğiniz tarih aralığında ${isGunu} iş günü var. Aralığı genişletin veya süreyi kısaltın.`,
    )
  }

  return hatalar
}

export function dosyalariKontrolEt(dosyalar: File[]) {
  if (dosyalar.length > enFazlaDosya) {
    return 'En fazla 3 dosya yükleyebilirsiniz.'
  }

  for (const dosya of dosyalar) {
    if (!/\.(pdf|jpe?g|png)$/i.test(dosya.name)) {
      return `"${dosya.name}" eklenemedi. Yalnızca PDF, JPG ve PNG dosyaları kabul edilir.`
    }

    if (dosya.size > enFazlaBoyut) {
      return `"${dosya.name}" çok büyük. Dosyalar en fazla 10 MB olabilir.`
    }
  }

  return ''
}
