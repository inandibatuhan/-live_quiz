import { apiIstegi } from '../../shared/api/istemci'
import type { KatilimSonucu, OturumaKatilIstegi, OturumDetay, OturumOlusturIstegi } from './tipler'

export function oturumOlustur(istek: OturumOlusturIstegi): Promise<OturumDetay> {
  return apiIstegi<OturumDetay>('/api/oturumlar', { method: 'POST', body: JSON.stringify(istek) })
}

export function oturumaKatil(istek: OturumaKatilIstegi): Promise<KatilimSonucu> {
  return apiIstegi<KatilimSonucu>('/api/oturumlar/katil', { method: 'POST', body: JSON.stringify(istek) })
}

export function oturumDetayGetir(oturumId: string): Promise<OturumDetay> {
  return apiIstegi<OturumDetay>(`/api/oturumlar/${oturumId}`)
}
