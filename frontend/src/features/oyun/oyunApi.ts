import { apiIstegi } from '../../shared/api/istemci'
import type { CevapGonderIstegi, CevapSonuc, OturumSonuc, OyunDurum } from './tipler'

const yol = (oturumId: string) => `/api/oturumlar/${oturumId}`

/** Lobi -> 1. soru (Host) */
export function oturumuBaslat(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${yol(oturumId)}/baslat`, { method: 'POST' })
}

/**
 * Sonraki soruya gecer; son sorudaysa oyunu bitirir (Host).
 * beklenenSira: ekranin gordugu soru. Sunucu baska sorudaysa istek yok sayilir (cift tiklamada soru atlanmaz).
 */
export function sonrakiSoruyaGec(oturumId: string, beklenenSira?: number): Promise<OyunDurum> {
  const sorgu = beklenenSira === undefined ? '' : `?beklenenSira=${beklenenSira}`
  return apiIstegi<OyunDurum>(`${yol(oturumId)}/sonraki-soru${sorgu}`, { method: 'POST' })
}

/** Anlik durum: ekranlar 2 saniyede bir cagirir */
export function oyunDurumuGetir(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${yol(oturumId)}/durum`)
}

/** Oyuncunun cevabi; puan sunucuda hesaplanir */
export function cevapGonder(oturumId: string, istek: CevapGonderIstegi): Promise<CevapSonuc> {
  return apiIstegi<CevapSonuc>(`${yol(oturumId)}/cevapla`, { method: 'POST', body: JSON.stringify(istek) })
}

/** Final siralamasi ve soru istatistikleri */
export function oturumSonuclariniGetir(oturumId: string): Promise<OturumSonuc> {
  return apiIstegi<OturumSonuc>(`${yol(oturumId)}/sonuclar`)
}

/** Ek: lobiyi kapatir veya oyunu erken bitirir (Host) */
export function oyunuBitir(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${yol(oturumId)}/bitir`, { method: 'POST' })
}
