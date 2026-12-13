import { useCallback, useEffect, useState } from 'react'
import { apiIstegi } from '../../shared/api/istemci'
import { oturumuGetir } from '../kullanici/oturum'

export type KlasorTuru = 'Soru' | 'Not'
export type KlasorRengi = 'mor' | 'pembe' | 'sari' | 'mavi' | 'yesil' | 'turuncu'

export interface KlasorItem {
  id: string
  tur: KlasorTuru
  ad: string
  renk: KlasorRengi
  kayitSayisi: number
}

/** Secili filtre: tum kayitlar, klasorsuz olanlar veya bir klasorun id'si */
export type KlasorSecimi = 'tumu' | 'klasorsuz' | string

export const KLASOR_RENKLERI: Record<KlasorRengi, { nokta: string; rozet: string }> = {
  mor: { nokta: 'bg-violet-500', rozet: 'bg-violet-100 text-violet-700' },
  pembe: { nokta: 'bg-pink-500', rozet: 'bg-pink-100 text-pink-700' },
  sari: { nokta: 'bg-amber-400', rozet: 'bg-amber-100 text-amber-800' },
  mavi: { nokta: 'bg-sky-500', rozet: 'bg-sky-100 text-sky-700' },
  yesil: { nokta: 'bg-emerald-500', rozet: 'bg-emerald-100 text-emerald-700' },
  turuncu: { nokta: 'bg-orange-500', rozet: 'bg-orange-100 text-orange-700' },
}

const kullaniciId = () => oturumuGetir()?.kullaniciId ?? ''

export const klasorleriListele = (tur: KlasorTuru) =>
  apiIstegi<KlasorItem[]>(`/api/klasorler?kullaniciId=${kullaniciId()}&tur=${tur}`)

export const klasorEkle = (tur: KlasorTuru, ad: string, renk: KlasorRengi) =>
  apiIstegi<KlasorItem>('/api/klasorler', {
    method: 'POST',
    body: JSON.stringify({ kullaniciId: kullaniciId(), tur, ad, renk }),
  })

export const klasorGuncelle = (k: KlasorItem, ad: string, renk: KlasorRengi) =>
  apiIstegi<KlasorItem>(`/api/klasorler/${k.id}`, {
    method: 'PUT',
    body: JSON.stringify({ kullaniciId: kullaniciId(), tur: k.tur, ad, renk }),
  })

export const klasorSil = (id: string) =>
  apiIstegi<void>(`/api/klasorler/${id}?kullaniciId=${kullaniciId()}`, { method: 'DELETE' })

/** Klasor listesini yukler; yenile() ile tekrar ceker (kayit sayilari degisince). */
export function useKlasorler(tur: KlasorTuru) {
  const [klasorler, setKlasorler] = useState<KlasorItem[]>([])
  const [sayac, setSayac] = useState(0)
  const yenile = useCallback(() => setSayac((n) => n + 1), [])

  useEffect(() => {
    let aktif = true
    klasorleriListele(tur)
      .then((v) => aktif && setKlasorler(v))
      .catch(() => {})
    return () => {
      aktif = false
    }
  }, [tur, sayac])

  return { klasorler, yenile }
}
