import type { IlerlemeTuru, KatilimSonucu, OturumDurumu } from '../oturum/tipler'
import type { PuanlamaTuru } from '../quiz/tipler'

export interface CanliSecenek {
  id: string
  metin: string
  sira: number
  /** Sunucuya her zaman, oyuncuya sadece sonuc asamasinda dolu gelir. */
  dogruMu: boolean | null
  cevapSayisi: number
}

export interface CanliSoru {
  id: string
  metin: string
  soruNo: number
  toplamSoru: number
  sureSaniye: number
  puan: number
  secenekler: CanliSecenek[]
}

export interface SiralamaSatiri {
  sira: number
  katilimciId: string
  takmaAd: string
  puan: number
}

export interface SunucuGorunumu {
  oturumId: string
  kod: string
  quizBaslik: string
  durum: OturumDurumu
  puanlamaTuru: PuanlamaTuru
  ilerlemeTuru: IlerlemeTuru
  toplamSoru: number
  soru: CanliSoru | null
  kalanMs: number
  cevapVerenSayisi: number
  siralama: SiralamaSatiri[]
}

export interface OyuncuGorunumu {
  oturumId: string
  quizBaslik: string
  takmaAd: string
  durum: OturumDurumu
  puanlamaTuru: PuanlamaTuru
  soru: CanliSoru | null
  kalanMs: number
  cevabim: { secenekId: string; dogruMu: boolean; puan: number } | null
  toplamPuan: number
  sirasi: number
  katilimciSayisi: number
  siralama: SiralamaSatiri[]
}

/** Katilinca donen bilgi; tarayicida saklanir ki sayfa yenilenince oyuna devam edilebilsin. */
export type KatilimciBilgisi = KatilimSonucu

/** Kahoot tarzi renk + sekil: renk korlugu olanlar da secenekleri ayirt edebilsin */
export const SECENEK_STILLERI = [
  { renk: 'bg-rose-500 hover:bg-rose-600', sekil: '▲' },
  { renk: 'bg-sky-500 hover:bg-sky-600', sekil: '◆' },
  { renk: 'bg-amber-400 hover:bg-amber-500', sekil: '●' },
  { renk: 'bg-emerald-500 hover:bg-emerald-600', sekil: '■' },
]

const KATILIMCI_ANAHTARI = 'canliKatilimci'

export function katilimciyiKaydet(bilgi: KatilimciBilgisi) {
  localStorage.setItem(KATILIMCI_ANAHTARI, JSON.stringify(bilgi))
}

export function katilimciyiGetir(): KatilimciBilgisi | null {
  try {
    const metin = localStorage.getItem(KATILIMCI_ANAHTARI)
    return metin ? (JSON.parse(metin) as KatilimciBilgisi) : null
  } catch {
    return null
  }
}

export function katilimciyiSil() {
  localStorage.removeItem(KATILIMCI_ANAHTARI)
}
