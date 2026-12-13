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

export interface SifremiUnuttumSonucu {
  mesaj: string
  /** Sadece gelistirme ortaminda dolu gelir (e-posta altyapisi yok). */
  gelistirmeBaglantisi: string | null
}

export function sifremiUnuttum(email: string): Promise<SifremiUnuttumSonucu> {
  return apiIstegi<SifremiUnuttumSonucu>('/api/kullanici/sifremi-unuttum', {
    method: 'POST',
    body: JSON.stringify({ email }),
  })
}

export function sifreYenile(token: string, yeniSifre: string): Promise<{ basarili: boolean; mesaj: string }> {
  return apiIstegi('/api/kullanici/sifre-yenile', {
    method: 'POST',
    body: JSON.stringify({ token, yeniSifre }),
  })
}
