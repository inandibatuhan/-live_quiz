import { useCallback, useEffect, useRef, useState } from 'react'
import { Link, Navigate, useParams } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { PUANLAMA_ETIKETLERI } from '../quiz/tipler'
import { ilerle, oturumuBitir, sunucuGorunumu } from './canliApi'
import { useCanliYenile, useGeriSayim } from './canliHooklari'
import { Podyum, Sayac, SiralamaListesi } from './CanliParcalar'
import { SECENEK_STILLERI, type SunucuGorunumu } from './tipler'

/** Zamanli ilerlemede sonuc ekraninin ekranda kalma suresi */
const SONUC_SURESI_MS = 6000

/** Quizi yoneten kisinin ekrani (projeksiyona yansitilacak sekilde buyuk). */
export default function CanliSunucuSayfasi() {
  const { oturumId = '' } = useParams()
  const kullaniciId = oturumuGetir()?.kullaniciId ?? ''
  const [gorunum, setGorunum] = useState<SunucuGorunumu | null>(null)
  const [bitis, setBitis] = useState<number | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [mesgul, setMesgul] = useState(false)

  const uygula = useCallback((g: SunucuGorunumu) => {
    setGorunum(g)
    setBitis(g.durum === 'SoruAktif' ? Date.now() + g.kalanMs : null)
  }, [])

  const yenile = useCallback(() => {
    sunucuGorunumu(oturumId, kullaniciId)
      .then(uygula)
      .catch((err) => setHata(err instanceof Error ? err.message : 'Oturum yüklenemedi.'))
  }, [oturumId, kullaniciId, uygula])

  const bagli = useCanliYenile(oturumId, yenile)
  const kalanMs = useGeriSayim(bitis)

  async function islem(fn: () => Promise<SunucuGorunumu>) {
    setMesgul(true)
    setHata(null)
    try {
      uygula(await fn())
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İşlem başarısız.')
    } finally {
      setMesgul(false)
    }
  }

  // Sure dolunca otomatik olarak sonuca gec (ayni soru icin bir kez)
  const otomatikGecilen = useRef<number | null>(null)
  useEffect(() => {
    if (!gorunum || gorunum.durum !== 'SoruAktif' || bitis === null || kalanMs > 0) return
    const soruNo = gorunum.soru?.soruNo ?? 0
    if (otomatikGecilen.current === soruNo) return
    otomatikGecilen.current = soruNo
    ilerle(oturumId, kullaniciId, { durum: 'SoruAktif', soruNo })
      .then(uygula)
      .catch(() => {})
  }, [kalanMs, bitis, gorunum, oturumId, kullaniciId, uygula])

  // Zamanli oturumda sonuc gosterildikten sonra siradaki soruya kendiliginden gec
  const otomatikSoruNo =
    gorunum?.ilerlemeTuru === 'Zamanli' && gorunum.durum === 'SoruSonucu' ? (gorunum.soru?.soruNo ?? null) : null
  useEffect(() => {
    if (otomatikSoruNo === null) return
    const t = setTimeout(() => {
      ilerle(oturumId, kullaniciId, { durum: 'SoruSonucu', soruNo: otomatikSoruNo })
        .then(uygula)
        .catch(() => {})
    }, SONUC_SURESI_MS)
    return () => clearTimeout(t)
  }, [otomatikSoruNo, oturumId, kullaniciId, uygula])

  if (!gorunum) {
    return (
      <div className="mx-auto max-w-3xl p-6">
        {hata ? <p className="uyari-hata">{hata}</p> : <p className="text-slate-500">Oturum yükleniyor...</p>}
      </div>
    )
  }

  // Oyun henuz baslamadiysa lobi ekranina don
  if (gorunum.durum === 'Lobi') return <Navigate to={`/oturumlar/${oturumId}/lobi`} replace />

  const { durum, soru } = gorunum
  const bitti = durum === 'Tamamlandi' || durum === 'Iptal'
  const sonSoru = soru !== null && soru.soruNo >= gorunum.toplamSoru
  const enCokCevap = Math.max(1, ...(soru?.secenekler.map((s) => s.cevapSayisi) ?? [1]))

  return (
    <div className="mx-auto max-w-5xl space-y-5 p-6">
      {/* Ust bar */}
      <div className="flex flex-wrap items-center gap-3">
        <div className="min-w-0 flex-1">
          <p className="text-sm font-semibold text-fuchsia-600">🔴 CANLI · {PUANLAMA_ETIKETLERI[gorunum.puanlamaTuru]}</p>
          <h1 className="truncate text-2xl font-black text-slate-800">{gorunum.quizBaslik}</h1>
        </div>
        <span className={`rozet ${bagli ? 'bg-emerald-100 text-emerald-700' : 'bg-rose-100 text-rose-700'}`}>
          {bagli ? '● Bağlı' : '○ Bağlanıyor...'}
        </span>
        {!bitti && (
          <span className="rozet bg-violet-100 text-violet-700">Kod: {gorunum.kod}</span>
        )}
        {!bitti && (
          <button
            onClick={() => confirm('Oyun herkes için bitirilsin mi?') && islem(() => oturumuBitir(oturumId, kullaniciId))}
            className="rounded-xl px-3 py-2 text-sm font-bold text-rose-600 hover:bg-rose-50"
          >
            ⏹ Oyunu Bitir
          </button>
        )}
      </div>

      {hata && <p className="uyari-hata">{hata}</p>}

      {durum === 'Iptal' && (
        <div className="kart p-8 text-center">
          <p className="mb-4 text-lg font-bold text-slate-700">Bu oturum başlamadan kapatıldı.</p>
          <Link to="/quizler" className="buton-birincil">
            ← Quizlerime dön
          </Link>
        </div>
      )}

      {/* SORU / SONUC */}
      {(durum === 'SoruAktif' || durum === 'SoruSonucu') && soru && (
        <div className="space-y-4">
          <div className="kart flex items-center gap-5 p-6">
            {durum === 'SoruAktif' ? (
              <Sayac kalanMs={kalanMs} toplamSaniye={soru.sureSaniye} />
            ) : (
              <span className="text-5xl">📊</span>
            )}
            <div className="min-w-0 flex-1">
              <p className="text-sm font-bold text-violet-600">
                Soru {soru.soruNo}/{soru.toplamSoru} · ⭐ {soru.puan} puan
              </p>
              <h2 className="text-2xl font-black text-slate-800 sm:text-3xl">{soru.metin}</h2>
            </div>
            <div className="text-center">
              <p className="text-4xl font-black text-fuchsia-600">{gorunum.cevapVerenSayisi}</p>
              <p className="text-xs font-semibold text-slate-500">/ {gorunum.siralama.length} cevap</p>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            {soru.secenekler.map((s, i) => {
              const stil = SECENEK_STILLERI[i % 4]
              const soluk = durum === 'SoruSonucu' && !s.dogruMu
              return (
                <div
                  key={s.id}
                  className={`relative overflow-hidden rounded-2xl p-5 text-white shadow-lg transition ${stil.renk} ${
                    soluk ? 'opacity-40' : ''
                  }`}
                >
                  {durum === 'SoruSonucu' && (
                    <div
                      className="absolute inset-y-0 left-0 bg-black/15"
                      style={{ width: `${(s.cevapSayisi / enCokCevap) * 100}%` }}
                    />
                  )}
                  <div className="relative flex items-center gap-3 text-xl font-bold">
                    <span className="text-2xl">{stil.sekil}</span>
                    <span className="flex-1">{s.metin}</span>
                    {durum === 'SoruSonucu' && (
                      <span className="text-2xl font-black">
                        {s.dogruMu && '✔ '}
                        {s.cevapSayisi}
                      </span>
                    )}
                  </div>
                </div>
              )
            })}
          </div>

          <div className="flex justify-end">
            {durum === 'SoruAktif' ? (
              <button
                disabled={mesgul}
                onClick={() => islem(() => ilerle(oturumId, kullaniciId, { durum: 'SoruAktif', soruNo: soru.soruNo }))}
                className="buton-birincil px-6 py-3"
              >
                ⏭ Süreyi bitir, cevabı göster
              </button>
            ) : (
              <button
                disabled={mesgul}
                onClick={() => islem(() => ilerle(oturumId, kullaniciId, { durum: 'SoruSonucu', soruNo: soru.soruNo }))}
                className="buton-vurgu px-8 py-3 text-lg"
              >
                {sonSoru ? '🏁 Sonuçları Göster' : '▶ Sonraki Soru'}
              </button>
            )}
          </div>

          {durum === 'SoruSonucu' && (
            <div className="kart p-5">
              <h3 className="mb-3 font-bold text-slate-700">🏆 Sıralama</h3>
              <SiralamaListesi siralama={gorunum.siralama.slice(0, 5)} />
            </div>
          )}
        </div>
      )}

      {/* BITTI */}
      {durum === 'Tamamlandi' && (
        <div className="space-y-5">
          <div className="kart p-6 text-center">
            <p className="text-5xl">🎉</p>
            <h2 className="mt-2 text-3xl font-black text-slate-800">Oyun bitti!</h2>
            <div className="mx-auto mt-6 max-w-md">
              <Podyum siralama={gorunum.siralama} />
            </div>
          </div>
          <div className="kart p-5">
            <h3 className="mb-3 font-bold text-slate-700">📋 Tüm sonuçlar</h3>
            <SiralamaListesi siralama={gorunum.siralama} />
          </div>
          <div className="text-center">
            <Link to="/quizler" className="buton-birincil">
              ← Quizlerime dön
            </Link>
          </div>
        </div>
      )}
    </div>
  )
}
