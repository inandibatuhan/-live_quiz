import { apiIstegi } from '../../shared/api/istemci'
import type { OrnekTabloItem, OrnekTabloEkleIstegi, OrnekTabloGuncelleIstegi } from './tipler'

const BASE_PATH = '/api/ornek-tablo'

export function listele(): Promise<OrnekTabloItem[]> {
  return apiIstegi<OrnekTabloItem[]>(BASE_PATH)
}

export function getir(id: string): Promise<OrnekTabloItem> {
  return apiIstegi<OrnekTabloItem>(`${BASE_PATH}/${id}`)
}

export function ekle(istek: OrnekTabloEkleIstegi): Promise<OrnekTabloItem> {
  return apiIstegi<OrnekTabloItem>(BASE_PATH, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function guncelle(id: string, istek: OrnekTabloGuncelleIstegi): Promise<OrnekTabloItem> {
  return apiIstegi<OrnekTabloItem>(`${BASE_PATH}/${id}`, {
    method: 'PUT',
    body: JSON.stringify(istek),
  })
}

export function sil(id: string): Promise<void> {
  return apiIstegi<void>(`${BASE_PATH}/${id}`, {
    method: 'DELETE',
  })
}
