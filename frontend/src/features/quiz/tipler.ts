import type { SoruItem } from '../soru/tipler'

export type PuanlamaTuru = 'Statik' | 'HizaBagli'

export const PUANLAMA_ETIKETLERI: Record<PuanlamaTuru, string> = {
  Statik: 'Statik (sabit puan)',
  HizaBagli: 'Hıza bağlı',
}

export interface QuizItem {
  id: string
  baslik: string
  aciklama: string | null
  varsayilanPuanlamaTuru: PuanlamaTuru
  varsayilanSureSaniye: number
  soruSayisi: number
  olusturulmaTarihi: string
}

export interface QuizDetay {
  id: string
  kullaniciId: string
  baslik: string
  aciklama: string | null
  varsayilanPuanlamaTuru: PuanlamaTuru
  varsayilanSureSaniye: number
  olusturulmaTarihi: string
  sorular: SoruItem[]
}

export interface QuizEkleIstegi {
  kullaniciId: string
  baslik: string
  aciklama?: string
  varsayilanPuanlamaTuru: PuanlamaTuru
  varsayilanSureSaniye: number
}
