import type { PuanlamaTuru } from '../quiz/tipler'

export type OturumDurumu = 'Lobi' | 'SoruAktif' | 'SoruSonucu' | 'Tamamlandi' | 'Iptal'
export type IlerlemeTuru = 'Manuel' | 'Zamanli'

export const ILERLEME_ETIKETLERI: Record<IlerlemeTuru, string> = {
  Manuel: 'Manuel (sen geçersin)',
  Zamanli: 'Zamanlı (otomatik geçer)',
}

export interface OturumOlusturIstegi {
  quizId: string
  hostKullaniciId: string
  puanlamaTuru: PuanlamaTuru
  ilerlemeTuru: IlerlemeTuru
}

export interface OturumaKatilIstegi {
  katilimKodu: string
  takmaAd: string
  /** Giris yapildiysa dolu, misafirde null */
  kullaniciId: string | null
}

export interface LobiKatilimcisi {
  id: string
  takmaAd: string
  geciciMi: boolean
  toplamPuan: number
  olusturulmaTarihi: string
}

export interface OturumDetay {
  id: string
  quizId: string
  quizBasligi: string
  katilimKodu: string
  durum: OturumDurumu
  puanlamaTuru: PuanlamaTuru
  ilerlemeTuru: IlerlemeTuru
  katilimcilar: LobiKatilimcisi[]
}

export interface KatilimSonucu {
  oturumId: string
  katilimciId: string
  takmaAd: string
  geciciMi: boolean
  anahtar: string
}
