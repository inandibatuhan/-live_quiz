export interface OrnekTabloItem {
  id: string
  baslik: string
  aciklama?: string | null
  aktifMi: boolean
  olusturulmaTarihi: string
  guncellenmeTarihi?: string | null
}

export interface OrnekTabloEkleIstegi {
  baslik: string
  aciklama?: string
  aktifMi: boolean
}

export interface OrnekTabloGuncelleIstegi {
  baslik: string
  aciklama?: string
  aktifMi: boolean
}
