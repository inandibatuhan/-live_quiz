import { apiIstegi } from '../../shared/api/istemci'
import type { KatilimciBilgisi, OturumDurumu, OyuncuGorunumu, SunucuGorunumu } from './tipler'

const B = '/api/canli'
const post = <T,>(yol: string, govde: unknown) =>
  apiIstegi<T>(`${B}${yol}`, { method: 'POST', body: JSON.stringify(govde) })

export const canliBaslat = (quizId: string, kullaniciId: string) =>
  post<{ oturumId: string; kod: string }>('/oturumlar', { quizId, kullaniciId })

export const sunucuGorunumu = (oturumId: string, kullaniciId: string) =>
  apiIstegi<SunucuGorunumu>(`${B}/oturumlar/${oturumId}?kullaniciId=${kullaniciId}`)

/** beklenen: istemcinin gordugu durum; sunucuda degismisse istek yok sayilir (cift ilerleme olmaz). */
export const ilerle = (oturumId: string, kullaniciId: string, beklenen?: { durum: OturumDurumu; soruNo: number }) =>
  post<SunucuGorunumu>(`/oturumlar/${oturumId}/ilerle`, {
    kullaniciId,
    beklenenDurum: beklenen?.durum,
    beklenenSoruNo: beklenen?.soruNo,
  })

export const oturumuBitir = (oturumId: string, kullaniciId: string) =>
  post<SunucuGorunumu>(`/oturumlar/${oturumId}/bitir`, { kullaniciId })

export const oyunaKatil = (kod: string, takmaAd: string) => post<KatilimciBilgisi>('/katil', { kod, takmaAd })

export const oyuncuGorunumu = (k: KatilimciBilgisi) =>
  apiIstegi<OyuncuGorunumu>(`${B}/oyuncu/${k.katilimciId}?anahtar=${encodeURIComponent(k.anahtar)}`)

export const cevapVer = (k: KatilimciBilgisi, secenekId: string) =>
  post<OyuncuGorunumu>(`/oyuncu/${k.katilimciId}/cevap`, { anahtar: k.anahtar, secenekId })
