import { useState, type FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { katilimciyiKaydet } from '../canli/tipler'
import { oturumuGetir } from '../kullanici/oturum'
import { oturumaKatil } from './oturumApi'

/** Kod kutusu: sadece harf ve rakam, hep buyuk harf (Turkce klavyede i -> I) */
const kodDuzelt = (metin: string) =>
  metin
    .toUpperCase()
    .replace(/İ/g, 'I')
    .replace(/[^A-Z0-9]/g, '')
    .slice(0, 6)

/** Herkese acik: kod + takma ad ile lobiye katilim (uyelik gerekmez). QR kod /katil?kod=... adresini acar. */
export default function KatilSayfasi() {
  const navigate = useNavigate()
  const [parametreler] = useSearchParams()
  const [kod, setKod] = useState(() => kodDuzelt(parametreler.get('kod') ?? ''))
  const [takmaAd, setTakmaAd] = useState('')
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      const kullaniciId = oturumuGetir()?.kullaniciId ?? null
      katilimciyiKaydet(await oturumaKatil({ katilimKodu: kod, takmaAd, kullaniciId }))
      navigate('/oyna', { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Oturuma katılınamadı.')
      setYukleniyor(false)
    }
  }

  return (
    <div className="flex min-h-[calc(100vh-65px)] items-center justify-center p-4">
      <form onSubmit={gonder} className="w-full max-w-sm space-y-4 text-center">
        <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-3xl bg-gradient-to-br from-violet-500 via-fuchsia-500 to-amber-400 text-4xl shadow-lg">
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
