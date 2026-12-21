import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { useOyunDurumu } from '../oyun/oyunHooklari'
import { oyuncuyuKaydet, type OyuncuBilgisi } from '../oyun/tipler'
import { oturumaKatil } from './oturumApi'

/** Kod kutusu: sadece harf ve rakam, hep buyuk harf (Turkce klavyede i -> I) */
const kodDuzelt = (metin: string) =>
  metin
    .toUpperCase()
    .replace(/İ/g, 'I')
    .replace(/[^A-Z0-9]/g, '')
    .slice(0, 6)

/**
 * Herkese acik: kod + takma ad ile lobiye katilim (uyelik gerekmez). QR kod /katil?kod=... adresini acar.
 * Katilinca bekleme ekrani gosterilir; durum 2 sn'de bir sorgulanir, quiz baslayinca oyun ekranina gecilir.
 */
export default function KatilSayfasi() {
  const navigate = useNavigate()
  const [parametreler] = useSearchParams()
  const [kod, setKod] = useState(() => kodDuzelt(parametreler.get('kod') ?? ''))
  const [takmaAd, setTakmaAd] = useState('')
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [katildim, setKatildim] = useState<OyuncuBilgisi | null>(null)

  // Bekleme ekrani: katildiktan sonra oyun durumu 2 saniyede bir sorgulanir
  const { durum } = useOyunDurumu(katildim?.oturumId)
  useEffect(() => {
    if (katildim && durum?.durum === 'SoruAktif') navigate(`/oyun/${katildim.oturumId}`, { replace: true })
  }, [durum?.durum, katildim, navigate])

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      const kullaniciId = oturumuGetir()?.kullaniciId ?? null
      const sonuc = await oturumaKatil({ katilimKodu: kod, takmaAd, kullaniciId })
      // katilimciId sessionStorage'a kaydedilir: oyun ekrani cevap gonderirken bunu kullanir
      const bilgi = { oturumId: sonuc.oturumId, katilimciId: sonuc.katilimciId, takmaAd: sonuc.takmaAd }
      oyuncuyuKaydet(bilgi)
      setKatildim(bilgi)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Oturuma katılınamadı.')
      setYukleniyor(false)
    }
  }

  if (katildim) {
    return (
      <div className="flex min-h-[calc(100vh-65px)] items-center justify-center p-4">
        <div className="kart w-full max-w-sm p-8 text-center">
          {durum?.durum === 'Iptal' ? (
            <>
              <p className="text-6xl">🚪</p>
              <h1 className="mt-3 text-2xl font-black text-slate-800">Lobi kapatıldı</h1>
              <p className="mt-1 mb-5 text-slate-600">Host quizi başlatmadan lobiyi kapattı.</p>
              <Link to="/katil" reloadDocument className="buton-vurgu">Başka bir koda katıl</Link>
            </>
          ) : (
            <>
              <p className="text-6xl">✅</p>
              <h1 className="mt-3 text-2xl font-black text-slate-800">Hoş geldin {katildim.takmaAd}!</h1>
              <p className="mt-1 text-slate-600">Lobiye katıldın. Host quizi başlatınca soru ekranı kendiliğinden açılacak.</p>
              <p className="mt-6 animate-pulse font-semibold text-fuchsia-600">
                {durum ? `Lobide ${durum.toplamKatilimciSayisi} kişi var` : 'Bekleniyor...'}
              </p>
            </>
          )}
        </div>
      </div>
    )
  }

  return (
    <div className="flex min-h-[calc(100vh-65px)] items-center justify-center p-4">
      <form onSubmit={gonder} className="w-full max-w-sm space-y-4 text-center">
        <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-3xl bg-linear-to-br from-violet-500 via-fuchsia-500 to-amber-400 text-4xl shadow-lg">
          🎮
        </div>
        <h1 className="text-3xl font-black text-slate-800">Quize Katıl</h1>
        <div className="kart space-y-3 p-6">
          <input
            autoCapitalize="characters"
            autoComplete="off"
            spellCheck={false}
            autoFocus={!kod}
            required
            minLength={6}
            value={kod}
            onChange={(e) => setKod(kodDuzelt(e.target.value))}
            placeholder="Katılım kodu"
            aria-label="Katılım kodu"
            className="girdi mt-0 text-center font-mono text-3xl font-black tracking-[0.3em] placeholder:font-sans placeholder:text-xl placeholder:font-bold placeholder:tracking-normal"
          />
          <input
            required
            autoFocus={!!kod}
            maxLength={50}
            value={takmaAd}
            onChange={(e) => setTakmaAd(e.target.value)}
            placeholder="Takma adın"
            aria-label="Takma ad"
            className="girdi mt-0 text-center text-lg font-bold"
          />
          {hata && <p className="uyari-hata">{hata}</p>}
          <button disabled={yukleniyor} className="buton-vurgu w-full py-3 text-lg">
            {yukleniyor ? 'Katılınıyor...' : 'Katıl 🚀'}
          </button>
        </div>
        <p className="text-sm text-slate-500">Kodu quizi yöneten kişinin ekranında görebilirsin.</p>
      </form>
    </div>
  )
}
