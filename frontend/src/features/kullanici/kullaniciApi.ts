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

/** Kayitli e-postaya 6 haneli sifirlama kodu gonderilir (hesap var mi belli olmaz). */
export function sifremiUnuttum(email: string): Promise<{ mesaj: string }> {
  return apiIstegi('/api/kullanici/sifremi-unuttum', {
    method: 'POST',
    body: JSON.stringify({ email }),
  })
}

export function sifreYenile(email: string, kod: string, yeniSifre: string): Promise<{ basarili: boolean; mesaj: string }> {
  return apiIstegi('/api/kullanici/sifre-yenile', {
    method: 'POST',
    body: JSON.stringify({ email, kod, yeniSifre }),
  })
}
