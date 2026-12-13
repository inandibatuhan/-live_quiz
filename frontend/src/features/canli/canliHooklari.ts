import { useEffect, useRef, useState } from 'react'
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { API_URL } from '../../shared/api/istemci'

/**
 * Oturumun SignalR grubuna baglanir; sunucu "Yenile" dediginde (ve yeniden baglaninca)
 * yenile() cagrilir. Baglanti koparsa otomatik yeniden dener.
 */
export function useCanliYenile(oturumId: string | undefined, yenile: () => void) {
  const yenileRef = useRef(yenile)
  useEffect(() => {
    yenileRef.current = yenile
  })
  const [bagli, setBagli] = useState(false)

  useEffect(() => {
    if (!oturumId) return
    const baglanti = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hub/canli`)
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()

    baglanti.on('Yenile', () => {
      yenileRef.current()
    })
    baglanti.onreconnecting(() => setBagli(false))
    baglanti.onreconnected(async () => {
      await baglanti.invoke('OturumuDinle', oturumId)
      setBagli(true)
      yenileRef.current()
    })

    let iptal = false
    // React (gelistirme modunda) efekti iki kez calistirir; baglanti kurulurken
    // durdurmak konsola hata basar. Bu yuzden baslama bitince durdurulur.
    const baslangic = baglanti
      .start()
      .then(() => baglanti.invoke('OturumuDinle', oturumId))
      .then(() => {
        if (iptal) return
        setBagli(true)
        yenileRef.current()
      })
      .catch(() => !iptal && setBagli(false))

    return () => {
      iptal = true
      void baslangic.finally(() => baglanti.stop())
    }
  }, [oturumId])

  return bagli
}

/** Bitis anina (Date.now() cinsinden) kalan milisaniye; 250 ms'de bir guncellenir. */
export function useGeriSayim(bitis: number | null) {
  const [simdi, setSimdi] = useState(() => Date.now())
  useEffect(() => {
    if (bitis === null) return
    const t = setInterval(() => setSimdi(Date.now()), 250)
    return () => clearInterval(t)
  }, [bitis])
  return bitis === null ? 0 : Math.max(0, bitis - simdi)
}
