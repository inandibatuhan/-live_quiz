import { useState, type FormEvent } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { oyunaKatil } from './canliApi'
import { katilimciyiKaydet } from './tipler'

/** Herkese acik: 6 haneli kod + takma ad ile canli oyuna katilim (uyelik gerekmez). */
export default function KatilSayfasi() {
  const navigate = useNavigate()
  const [parametreler] = useSearchParams()
  const [kod, setKod] = useState((parametreler.get('kod') ?? '').replace(/\D/g, '').slice(0, 6))
  const [takmaAd, setTakmaAd] = useState('')
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      katilimciyiKaydet(await oyunaKatil(kod, takmaAd))
      navigate('/oyna', { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Oyuna katılınamadı.')
      setYukleniyor(false)
    }
  }

  return (
    <div className="flex min-h-[calc(100vh-65px)] items-center justify-center p-4">
      <form onSubmit={gonder} className="w-full max-w-sm space-y-4 text-center">
        <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-3xl bg-gradient-to-br from-violet-500 via-fuchsia-500 to-amber-400 text-4xl shadow-lg">
          🎮
        </div>
        <h1 className="text-3xl font-black text-slate-800">Oyuna Katıl</h1>
        <div className="kart space-y-3 p-6">
          <input
            inputMode="numeric"
            autoFocus={!kod}
            required
            pattern="\d{6}"
            maxLength={6}
            value={kod}
            onChange={(e) => setKod(e.target.value.replace(/\D/g, '').slice(0, 6))}
            placeholder="Oyun kodu"
            aria-label="Oyun kodu"
            className="girdi mt-0 text-center font-mono text-3xl font-black tracking-[0.3em]"
          />
          <input
            required
            autoFocus={!!kod}
            minLength={2}
            maxLength={20}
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
