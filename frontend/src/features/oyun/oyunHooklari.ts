import { useCallback, useEffect, useState } from 'react'
import { useCanliYenile } from '../canli/canliHooklari'
import { oyunDurumuGetir } from './oyunApi'
import type { OyunDurum } from './tipler'

/** Durum sorgulama araligi */
const SORGULAMA_MS = 2000

/**
 * Oyunun anlik durumunu 2 saniyede bir (setInterval) sunucudan ceker.
 * Ek olarak SignalR "yenile" haberi gelirse 2 saniyeyi beklemeden hemen yeniler.
 * bitis: aktif sorunun bitecegi an (Date.now() cinsinden); geri sayim buna gore yapilir.
 */
export function useOyunDurumu(oturumId: string | undefined) {
  const [durum, setDurum] = useState<OyunDurum | null>(null)
  const [bitis, setBitis] = useState<number | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  /** Sunucudan gelen durumu ekrana uygular (sorgulamadan veya buton isleminden gelebilir) */
  const uygula = useCallback((yeni: OyunDurum) => {
    setDurum(yeni)
    setBitis(yeni.aktifSoru ? Date.now() + yeni.aktifSoru.kalanMs : null)
    setHata(null)
  }, [])

  const yenile = useCallback(() => {
    if (!oturumId) return
    oyunDurumuGetir(oturumId)
      .then(uygula)
      .catch((err) => setHata(err instanceof Error ? err.message : 'Bağlantı hatası.'))
  }, [oturumId, uygula])

  useEffect(() => {
    if (!oturumId) return
    yenile()
    const zamanlayici = setInterval(yenile, SORGULAMA_MS)
    return () => clearInterval(zamanlayici)
  }, [oturumId, yenile])

  useCanliYenile(oturumId, yenile)

  return { durum, bitis, hata, uygula, yenile }
}
