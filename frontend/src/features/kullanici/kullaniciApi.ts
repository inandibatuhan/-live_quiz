import { apiIstegi } from '../../shared/api/istemci'
import type { KayitIstegi, KayitSonucu } from './tipler'

export function kayitOl(istek: KayitIstegi): Promise<KayitSonucu> {
  return apiIstegi<KayitSonucu>('/api/kullanici/kayit', {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}
