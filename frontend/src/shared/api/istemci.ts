/**
 * Backend ile konusan ortak fetch sarmalayicisi.
 * API adresi .env dosyasindaki VITE_API_URL ile degistirilebilir.
 */
export const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5249'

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
