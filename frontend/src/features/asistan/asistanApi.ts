import { useEffect, useRef } from 'react'
import { apiIstegi } from '../../shared/api/istemci'

export interface AsistanDurumu {
  hazir: boolean
  model: string
}

export interface OzetSonucu {
  baslik: string
  ozet: string
  anahtarNoktalar: string[]
}

export interface UretilenSoru {
  metin: string
  secenekler: { metin: string; dogruMu: boolean }[]
  aciklama: string | null
}

export type OzetUzunlugu = 'kisa' | 'orta' | 'uzun'
export type Zorluk = 'kolay' | 'orta' | 'zor'

export const asistanDurumu = () => apiIstegi<AsistanDurumu>('/api/asistan/durum')

export const anahtarKaydet = (apiKey: string) =>
  apiIstegi<AsistanDurumu>('/api/asistan/anahtar', { method: 'POST', body: JSON.stringify({ apiKey }) })

export const anahtarSil = () => apiIstegi<AsistanDurumu>('/api/asistan/anahtar', { method: 'DELETE' })

export const notlariOzetle = (kullaniciId: string, notIdleri: string[], uzunluk: OzetUzunlugu) =>
  apiIstegi<OzetSonucu>('/api/asistan/ozetle', { method: 'POST', body: JSON.stringify({ kullaniciId, notIdleri, uzunluk }) })

export const soruUret = (kullaniciId: string, metin: string, adet: number, zorluk: Zorluk, secenekSayisi: number) =>
  apiIstegi<UretilenSoru[]>('/api/asistan/soru-uret', {
    method: 'POST',
    body: JSON.stringify({ kullaniciId, metin, adet, zorluk, secenekSayisi }),
  })

/** Asistan bir not veya soru ekleyince acik sayfalar kendini yenilesin diye yayinlanan olay */
export const VERI_DEGISTI = 'livequiz:veri-degisti'
export const veriDegisti = () => window.dispatchEvent(new Event(VERI_DEGISTI))

/** Asistan (veya baska bir yer) not/soru ekleyince fn calisir; sayfalar listesini yeniler. */
export function useVeriDegistiginde(fn: () => void) {
  const ref = useRef(fn)
  useEffect(() => {
    ref.current = fn
  })
  useEffect(() => {
    const dinle = () => ref.current()
    window.addEventListener(VERI_DEGISTI, dinle)
    return () => window.removeEventListener(VERI_DEGISTI, dinle)
  }, [])
}
