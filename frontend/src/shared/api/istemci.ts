/**
 * Backend ile konusan ortak fetch sarmalayicisi.
 *
 * API adresi: .env'deki VITE_API_URL (localhost disinda bir adres yazildiysa) kullanilir.
 * Yoksa sitenin acildigi bilgisayarin 5249 portu kullanilir. Boylece site
 * http://192.168.1.42:5173 adresinden acilinca (telefon, ayni Wi-Fi) backend de
 * http://192.168.1.42:5249 olur; .env'yi her ag icin degistirmek gerekmez.
 */
const ortamAdresi: string | undefined = import.meta.env.VITE_API_URL
export const API_URL =
  ortamAdresi && !ortamAdresi.includes('localhost')
    ? ortamAdresi
    : `${window.location.protocol}//${window.location.hostname}:5249`

export class ApiHatasi extends Error {
  durum: number
  detay: unknown

  constructor(durum: number, mesaj: string, detay?: unknown) {
    super(mesaj)
    this.durum = durum
    this.detay = detay
  }
}

export async function apiIstegi<T>(yol: string, secenekler: RequestInit = {}): Promise<T> {
  let cevap: Response
  try {
    cevap = await fetch(`${API_URL}${yol}`, {
      ...secenekler,
      headers: { 'Content-Type': 'application/json', ...secenekler.headers },
    })
  } catch {
    // Ag hatasi: backend kapali veya adres yanlis
    throw new ApiHatasi(0, 'Sunucuya ulasilamadi. Backend calisiyor mu?')
  }

  const metin = await cevap.text()
  let veri = null
  try {
    veri = metin ? JSON.parse(metin) : null
  } catch {
    // JSON olmayan cevap (ornegin 500 hata sayfasi); mesaj asagida genel hataya duser
  }

  if (!cevap.ok) {
    // Backend: { mesaj } (is kurali hatasi) veya ASP.NET ProblemDetails { errors: {...} }
    const mesaj =
      veri?.mesaj ??
      veri?.Mesaj ??
      (veri?.errors ? Object.values(veri.errors).flat().join(' ') : 'Beklenmeyen bir hata olustu')
    throw new ApiHatasi(cevap.status, mesaj, veri)
  }
  return veri as T
}
