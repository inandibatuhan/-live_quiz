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
