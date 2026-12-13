import { apiIstegi } from '../../shared/api/istemci'

export type NotRengi = 'sari' | 'pembe' | 'mor' | 'mavi' | 'yesil'

export interface NotMadde {
  id: string
  metin: string
  tamamlandi: boolean
  sira: number
}

export interface NotItem {
  id: string
  baslik: string
  icerik: string
  renk: NotRengi
  sabitlendi: boolean
  klasorId: string | null
  maddeler: NotMadde[]
  olusturulmaTarihi: string
  guncellenmeTarihi: string | null
}

export interface NotKaydetIstegi {
  kullaniciId: string
  baslik: string
  icerik: string
  renk: NotRengi
  sabitlendi: boolean
  klasorId: string | null
  maddeler: { metin: string; tamamlandi: boolean }[]
}

export const NOT_RENKLERI: Record<NotRengi, { kart: string; nokta: string; serit: string }> = {
  sari: { kart: 'bg-amber-100 border-amber-200', nokta: 'bg-amber-300', serit: 'bg-amber-400' },
  pembe: { kart: 'bg-pink-100 border-pink-200', nokta: 'bg-pink-300', serit: 'bg-pink-400' },
  mor: { kart: 'bg-violet-100 border-violet-200', nokta: 'bg-violet-300', serit: 'bg-violet-400' },
  mavi: { kart: 'bg-sky-100 border-sky-200', nokta: 'bg-sky-300', serit: 'bg-sky-400' },
  yesil: { kart: 'bg-emerald-100 border-emerald-200', nokta: 'bg-emerald-300', serit: 'bg-emerald-400' },
}

export const notlariListele = (kullaniciId: string) => apiIstegi<NotItem[]>(`/api/notlar?kullaniciId=${kullaniciId}`)

export const notEkle = (istek: NotKaydetIstegi) =>
  apiIstegi<NotItem>('/api/notlar', { method: 'POST', body: JSON.stringify(istek) })

export const notGuncelle = (id: string, istek: NotKaydetIstegi) =>
  apiIstegi<NotItem>(`/api/notlar/${id}`, { method: 'PUT', body: JSON.stringify(istek) })

export const maddeIsaretle = (notId: string, maddeId: string, kullaniciId: string, tamamlandi: boolean) =>
  apiIstegi<NotItem>(`/api/notlar/${notId}/maddeler/${maddeId}`, {
    method: 'PUT',
    body: JSON.stringify({ kullaniciId, tamamlandi }),
  })

export const notSil = (id: string, kullaniciId: string) =>
  apiIstegi<void>(`/api/notlar/${id}?kullaniciId=${kullaniciId}`, { method: 'DELETE' })

/** Not -> kaydetme istegi (sabitle gibi tek alan degisikliklerinde kullanilir) */
export const istegeCevir = (n: NotItem, kullaniciId: string): NotKaydetIstegi => ({
  kullaniciId,
  baslik: n.baslik,
  icerik: n.icerik,
  renk: n.renk,
  sabitlendi: n.sabitlendi,
  klasorId: n.klasorId,
  maddeler: n.maddeler.map((m) => ({ metin: m.metin, tamamlandi: m.tamamlandi })),
})
