import type { OturumKullanicisi } from './tipler'

/**
 * Giris yapan kullanicinin bilgisini localStorage'da 'kullanici' anahtariyla tutar.
 * Not: Bu gercek bir guvenlik/oturum mekanizmasi degildir (token yok);
 * sadece arayuzde kimin giris yaptigini gostermek icindir.
 */
const ANAHTAR = 'kullanici'

export function oturumuKaydet(kullanici: OturumKullanicisi) {
  localStorage.setItem(ANAHTAR, JSON.stringify(kullanici))
}

export function oturumuGetir(): OturumKullanicisi | null {
  const metin = localStorage.getItem(ANAHTAR)
  if (!metin) return null
  try {
    return JSON.parse(metin) as OturumKullanicisi
  } catch {
    // Bozuk veri varsa temizle, kullanici yeniden giris yapsin
    localStorage.removeItem(ANAHTAR)
    return null
  }
}

export function oturumuKapat() {
  localStorage.removeItem(ANAHTAR)
}
