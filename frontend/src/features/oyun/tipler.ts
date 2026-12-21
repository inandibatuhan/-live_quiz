import type { IlerlemeTuru, OturumDurumu } from '../oturum/tipler'
import type { PuanlamaTuru } from '../quiz/tipler'

// ---------------- Oyun durumu ----------------

/** Ekranda gosterilen sik. Dogru cevap bilgisi BILEREK yok. */
export interface OyunSecenek {
  id: string
  metin: string
  sira: number
}

export interface AktifSoru {
  oturumSorusuId: string
  metin: string
  sureSaniye: number
  puan: number
  baslamaZamani: string
  /** Sunucunun hesapladigi kalan sure (telefon saati farkli olsa da sayac dogru calissin) */
  kalanMs: number
  secenekler: OyunSecenek[]
}

export interface OyunDurum {
  oturumId: string
  quizBasligi: string
  durum: OturumDurumu
  ilerlemeTuru: IlerlemeTuru
  puanlamaTuru: PuanlamaTuru
  aktifSoruSirasi: number
  toplamSoruSayisi: number
  aktifSoru: AktifSoru | null
  cevapVerenSayisi: number
  toplamKatilimciSayisi: number
}

// ---------------- Cevaplama ----------------

export interface CevapGonderIstegi {
  oturumKatilimcisiId: string
  secenekId: string
}

export interface CevapSonuc {
  basarili: boolean
  mesaj: string
  dogruMu: boolean | null
  kazanilanPuan: number
  toplamPuan: number
}

// ---------------- Sonuclar ----------------

export interface SiralamaItem {
  sira: number
  katilimciId: string
  takmaAd: string
  toplamPuan: number
  dogruSayisi: number
}

export interface SecenekIstatistik {
  secenekId: string
  metin: string
  dogruMu: boolean
  secilmeSayisi: number
  yuzde: number
}

export interface SoruIstatistik {
  soruSirasi: number
  metin: string
  toplamCevap: number
  dogruSayisi: number
  dogruOraniYuzde: number
  secenekDagilimi: SecenekIstatistik[]
}

export interface OturumSonuc {
  quizBasligi: string
  durum: OturumDurumu
  siralama: SiralamaItem[]
  soruIstatistikleri: SoruIstatistik[]
}

/** Kahoot tarzi renk + sekil: renk korlugu olanlar da siklari ayirt edebilsin */
export const SECENEK_STILLERI = [
  { renk: 'bg-rose-500', sekil: '▲' },
  { renk: 'bg-sky-500', sekil: '◆' },
  { renk: 'bg-amber-400', sekil: '●' },
  { renk: 'bg-emerald-500', sekil: '■' },
]

/** Ilk 3 icin madalya */
export const MADALYA = ['🥇', '🥈', '🥉']

// ---------------- Oyuncu bilgisi (sessionStorage) ----------------

/**
 * Katilan oyuncunun bilgisi sessionStorage'da tutulur: her sekme ayri oyuncu olabilir
 * (ayni bilgisayarda 2 sekmeyle 2 oyuncu denenebilir) ve sekme kapaninca silinir.
 */
export interface OyuncuBilgisi {
  oturumId: string
  katilimciId: string
  takmaAd: string
}

const OYUNCU_ANAHTARI = 'oyuncu'

export function oyuncuyuKaydet(bilgi: OyuncuBilgisi) {
  sessionStorage.setItem(OYUNCU_ANAHTARI, JSON.stringify(bilgi))
}

export function oyuncuyuGetir(): OyuncuBilgisi | null {
  try {
    const metin = sessionStorage.getItem(OYUNCU_ANAHTARI)
    return metin ? (JSON.parse(metin) as OyuncuBilgisi) : null
  } catch {
    return null
  }
}

/** Sayfa yenilenirse ayni soruya verilen cevap kaybolmasin diye cevap sonucu da saklanir. */
export function cevabiKaydet(oturumSorusuId: string, secenekId: string, sonuc: CevapSonuc) {
  sessionStorage.setItem(`cevap-${oturumSorusuId}`, JSON.stringify({ secenekId, sonuc }))
}

export function cevabiGetir(oturumSorusuId: string): { secenekId: string; sonuc: CevapSonuc } | null {
  try {
    const metin = sessionStorage.getItem(`cevap-${oturumSorusuId}`)
    return metin ? JSON.parse(metin) : null
  } catch {
    return null
  }
}
