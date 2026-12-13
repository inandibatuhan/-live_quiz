import { apiIstegi } from '../../shared/api/istemci'

export type NotRengi = 'sari' | 'pembe' | 'mor' | 'mavi' | 'yesil'

export interface NotItem {
  id: string
  baslik: string
  icerik: string
  renk: NotRengi
  sabitlendi: boolean
  olusturulmaTarihi: string
  guncellenmeTarihi: string | null
}

export interface NotKaydetIstegi {
  kullaniciId: string
  baslik: string
  icerik: string
  renk: NotRengi
  sabitlendi: boolean
}

export const NOT_RENKLERI: Record<NotRengi, { kart: string; nokta: string }> = {
  sari: { kart: 'bg-amber-100 border-amber-200', nokta: 'bg-amber-300' },
  pembe: { kart: 'bg-pink-100 border-pink-200', nokta: 'bg-pink-300' },
  mor: { kart: 'bg-violet-100 border-violet-200', nokta: 'bg-violet-300' },
  mavi: { kart: 'bg-sky-100 border-sky-200', nokta: 'bg-sky-300' },
  yesil: { kart: 'bg-emerald-100 border-emerald-200', nokta: 'bg-emerald-300' },
}

export const notlariListele = (kullaniciId: string) => apiIstegi<NotItem[]>(`/api/notlar?kullaniciId=${kullaniciId}`)

export const notEkle = (istek: NotKaydetIstegi) =>
  apiIstegi<NotItem>('/api/notlar', { method: 'POST', body: JSON.stringify(istek) })

export const notGuncelle = (id: string, istek: NotKaydetIstegi) =>
  apiIstegi<NotItem>(`/api/notlar/${id}`, { method: 'PUT', body: JSON.stringify(istek) })

export const notSil = (id: string, kullaniciId: string) =>
  apiIstegi<void>(`/api/notlar/${id}?kullaniciId=${kullaniciId}`, { method: 'DELETE' })
