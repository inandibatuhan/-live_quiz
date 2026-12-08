export interface KayitIstegi {
  ad: string
  soyad: string
  email: string
  sifre: string
}

export interface KayitSonucu {
  basarili: boolean
  mesaj: string
  kullaniciId: string | null
}

export interface GirisIstegi {
  email: string
  sifre: string
}

export interface GirisSonucu {
  basarili: boolean
  mesaj: string
  kullaniciId: string | null
  adSoyad: string | null
}

/** Giris yapan kullanicinin localStorage'da tutulan bilgisi. */
export interface OturumKullanicisi {
  kullaniciId: string
  adSoyad: string
}
