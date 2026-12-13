export type SoruTuru = 'CoktanSecmeli' | 'DogruYanlis' | 'Klasik'

/** Kahoot tarzi 4 secenek rengi (zorunlu degil, arti puan). */
export const SECENEK_RENKLERI = ['bg-rose-500', 'bg-sky-500', 'bg-amber-400', 'bg-emerald-500']

export interface SecenekItem {
  id: string
  metin: string | null
  sira: number
  dogruMu: boolean
}

export interface SoruItem {
  id: string
  soruTuru: SoruTuru
  metin: string
  sira: number
  sureSaniye: number
  puan: number
  secenekler: SecenekItem[]
  /** Soru Deposu klasoru (bos = klasorsuz) */
  klasorId: string | null
}

export interface SecenekEkleIstegi {
  metin: string
  dogruMu: boolean
}

export interface SoruEkleIstegi {
  metin: string
  klasorId?: string | null
  sureSaniye: number
  puan: number
  secenekler: SecenekEkleIstegi[]
}

/** Soru Deposu satiri: soru + ait oldugu quiz */
export interface SoruDeposuItem {
  quizId: string
  quizBaslik: string
  soru: SoruItem
}
