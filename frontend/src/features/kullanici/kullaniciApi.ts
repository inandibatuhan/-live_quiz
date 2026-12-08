import { apiIstegi } from '../../shared/api/istemci'
import type { GirisIstegi, GirisSonucu, KayitIstegi, KayitSonucu } from './tipler'

export function kayitOl(istek: KayitIstegi): Promise<KayitSonucu> {
  return apiIstegi<KayitSonucu>('/api/kullanici/kayit', {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function girisYap(istek: GirisIstegi): Promise<GirisSonucu> {
  return apiIstegi<GirisSonucu>('/api/kullanici/giris', {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}
