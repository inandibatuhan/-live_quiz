import { QRCodeSVG } from 'qrcode.react'
import { useCallback, useState } from 'react'
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom'
import { useCanliYenile } from '../canli/canliHooklari'
import { oturumuBaslat, oyunuBitir } from '../oyun/oyunApi'
import { PUANLAMA_ETIKETLERI } from '../quiz/tipler'
import { oturumDetayGetir } from './oturumApi'
import { ILERLEME_ETIKETLERI, type OturumDetay } from './tipler'

/** Host'un bekleme ekrani: katilim kodu, QR kod ve katilan kisiler. */
export default function LobiSayfasi() {
  const { oturumId = '' } = useParams()
  const navigate = useNavigate()
  const [oturum, setOturum] = useState<OturumDetay | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [mesgul, setMesgul] = useState(false)
  const [kopyalanan, setKopyalanan] = useState<'kod' | 'link' | null>(null)

  const yenile = useCallback(() => {
    oturumDetayGetir(oturumId)
      .then((veri) => {
        setOturum(veri)
        setHata(null)
      })
      .catch((err) => setHata(err instanceof Error ? err.message : 'Oturum yüklenemedi.'))
  }, [oturumId])

  // Biri katilinca sunucu haber verir (SignalR), liste kendiliginden yenilenir.
  // Baglanti kurulamazsa "Yenile" butonu ayni isi yapar.
  useCanliYenile(oturumId, yenile)

  async function islem(fn: () => Promise<unknown>, sonraki: string) {
    setMesgul(true)
    setHata(null)
    try {
      await fn()
      navigate(sonraki, { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İşlem başarısız.')
      setMesgul(false)
    }
  }

  async function kopyala(tur: 'kod' | 'link', metin: string) {
    try {
      await navigator.clipboard.writeText(metin)
      setKopyalanan(tur)
      setTimeout(() => setKopyalanan(null), 1500)
    } catch {
      setHata('Kopyalanamadı. Kodu elle yazabilirsin.')
    }
  }

  if (!oturum) {
    return (
      <div className="mx-auto max-w-3xl space-y-4 p-6">
        {hata ? (
          <>
            <p role="alert" className="uyari-hata">{hata}</p>
            <button onClick={yenile} className="buton-hayalet text-sm">🔄 Yenile</button>
          </>
        ) : (
          <p className="text-slate-500">Lobi yükleniyor...</p>
        )}
        <Link to="/quizler" className="baglanti block text-sm">← Quizlerim</Link>
      </div>
    )
  }

  // Oyun basladiysa oyun ekranina, bittiyse sonuc ekranina, kapatildiysa quize don
  if (oturum.durum === 'Tamamlandi') return <Navigate to={`/oturumlar/${oturum.id}/sonuc`} replace />
  if (oturum.durum === 'Iptal') return <Navigate to={`/quizler/${oturum.quizId}`} replace />
  if (oturum.durum !== 'Lobi') return <Navigate to={`/oturumlar/${oturum.id}/oyun`} replace />

  const katilimLinki = `${window.location.origin}/katil?kod=${oturum.katilimKodu}`
  const { katilimcilar } = oturum

  return (
    <div className="mx-auto max-w-5xl space-y-5 p-6">
      <div className="flex flex-wrap items-center gap-3">
        <div className="min-w-0 flex-1">
          <p className="text-sm font-semibold text-fuchsia-600">
            LOBİ · {PUANLAMA_ETIKETLERI[oturum.puanlamaTuru]} · {ILERLEME_ETIKETLERI[oturum.ilerlemeTuru]}
          </p>
          <h1 className="truncate text-2xl font-black text-slate-800">{oturum.quizBasligi}</h1>
        </div>
        <button
          disabled={mesgul}
          onClick={() =>
            confirm('Lobi kapatılsın mı? Katılanlar oyundan çıkar.') &&
            islem(() => oyunuBitir(oturumId), `/quizler/${oturum.quizId}`)
          }
          className="rounded-xl px-3 py-2 text-sm font-bold text-rose-600 hover:bg-rose-50"
        >
          Lobiyi kapat
        </button>
      </div>

      {hata && <p role="alert" className="uyari-hata">{hata}</p>}

      <div className="kart overflow-hidden">
        <div className="flex flex-col items-center justify-center gap-8 bg-linear-to-r from-violet-600 via-fuchsia-500 to-amber-400 p-8 text-center text-white md:flex-row">
          <div className="min-w-0">
            <p className="text-sm font-bold uppercase tracking-widest opacity-90">Katılım Kodu</p>
            <p data-testid="katilim-kodu" className="font-mono text-6xl font-black tracking-[0.15em] drop-shadow sm:text-8xl">
              {oturum.katilimKodu}
            </p>
            <p className="mt-3 break-all text-sm opacity-90">{katilimLinki}</p>
          </div>
          <div className="shrink-0 rounded-2xl bg-white p-4 shadow-lg">
            <QRCodeSVG value={katilimLinki} size={180} title="Katılım QR kodu" />
          </div>
        </div>
        <div className="flex flex-wrap items-center justify-center gap-3 p-5">
          <button onClick={() => kopyala('kod', oturum.katilimKodu)} className="buton-hayalet text-sm">
            {kopyalanan === 'kod' ? '✓ Kopyalandı' : '📋 Kodu Kopyala'}
          </button>
          <button onClick={() => kopyala('link', katilimLinki)} className="buton-hayalet text-sm">
            {kopyalanan === 'link' ? '✓ Kopyalandı' : '🔗 Bağlantıyı Kopyala'}
          </button>
          <button
            disabled={mesgul || katilimcilar.length === 0}
            title={katilimcilar.length === 0 ? 'Önce en az bir kişi katılmalı' : undefined}
            onClick={() => islem(() => oturumuBaslat(oturumId), `/oturumlar/${oturumId}/oyun`)}
            className="buton-vurgu px-8 py-3 text-lg"
          >
            ▶ Quizi Başlat
          </button>
        </div>
      </div>

      <div className="kart p-5">
        <div className="mb-3 flex items-center justify-between">
          <h2 className="font-bold text-slate-700">👥 Katılımcılar ({katilimcilar.length})</h2>
          <button onClick={yenile} className="buton-hayalet px-3 py-1 text-sm">🔄 Yenile</button>
        </div>
        {katilimcilar.length === 0 ? (
          <p className="text-center text-slate-500">Katılımcılar bekleniyor...</p>
        ) : (
          <ul className="flex flex-wrap gap-2">
            {katilimcilar.map((k) => (
              <li
                key={k.id}
                className="flex max-w-full items-center gap-2 rounded-full bg-violet-100 px-4 py-2 font-bold text-violet-800"
              >
                <span className="truncate">{k.takmaAd}</span>
                <span className={`rozet ${k.geciciMi ? 'bg-white text-slate-600' : 'bg-emerald-100 text-emerald-700'}`}>
                  {k.geciciMi ? 'Misafir' : 'Üye'}
                </span>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  )
}
