import { useCallback, useState } from 'react'
import { Link, Navigate } from 'react-router-dom'
import { cevapVer, oyuncuGorunumu } from './canliApi'
import { useCanliYenile, useGeriSayim } from './canliHooklari'
import { Sayac, SiralamaListesi } from './CanliParcalar'
import { SECENEK_STILLERI, katilimciyiGetir, katilimciyiSil, type OyuncuGorunumu } from './tipler'

/** Katilimcinin telefon/bilgisayar ekrani. Sayfa yenilense de ayni katilimci olarak devam eder. */
export default function OyuncuSayfasi() {
  const [katilimci] = useState(katilimciyiGetir)
  const [gorunum, setGorunum] = useState<OyuncuGorunumu | null>(null)
  const [bitis, setBitis] = useState<number | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [gonderiliyor, setGonderiliyor] = useState(false)

  const uygula = useCallback((g: OyuncuGorunumu) => {
    setGorunum(g)
    setBitis(g.durum === 'SoruAktif' ? Date.now() + g.kalanMs : null)
  }, [])

  const yenile = useCallback(() => {
    if (!katilimci) return
    oyuncuGorunumu(katilimci)
      .then((g) => {
        uygula(g)
        setHata(null)
      })
      .catch((err) => setHata(err instanceof Error ? err.message : 'Bağlantı hatası.'))
  }, [katilimci, uygula])

  const bagli = useCanliYenile(katilimci?.oturumId, yenile)
  const kalanMs = useGeriSayim(bitis)

  if (!katilimci) return <Navigate to="/katil" replace />

  async function sec(secenekId: string) {
    if (!katilimci || gonderiliyor) return
    setGonderiliyor(true)
    try {
      uygula(await cevapVer(katilimci, secenekId))
      setHata(null)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Cevap gönderilemedi.')
    } finally {
      setGonderiliyor(false)
    }
  }

  function ayril() {
    katilimciyiSil()
  }

  if (!gorunum) {
    return (
      <div className="mx-auto max-w-md space-y-3 p-6 text-center">
        {hata ? (
          <>
            <p className="uyari-hata">{hata}</p>
            <Link to="/katil" onClick={ayril} className="buton-vurgu">
              Yeniden katıl
            </Link>
          </>
        ) : (
          <p className="text-slate-500">Bağlanılıyor...</p>
        )}
      </div>
    )
  }

  const { durum, soru, cevabim } = gorunum
  const sureDoldu = durum === 'SoruAktif' && bitis !== null && kalanMs === 0

  return (
    <div className="mx-auto flex min-h-[calc(100vh-65px)] max-w-2xl flex-col gap-4 p-4">
      {/* Ust bilgi */}
      <div className="kart flex items-center gap-3 px-4 py-3">
        <span className="flex h-10 w-10 items-center justify-center rounded-full bg-gradient-to-br from-amber-300 to-orange-400 font-black text-amber-950">
          {gorunum.takmaAd[0]?.toLocaleUpperCase('tr-TR')}
        </span>
        <div className="min-w-0 flex-1">
          <p className="truncate font-black text-slate-800">{gorunum.takmaAd}</p>
          <p className="truncate text-xs text-slate-500">{gorunum.quizBaslik}</p>
        </div>
        <div className="text-right">
          <p className="font-black tabular-nums text-violet-700">{gorunum.toplamPuan.toLocaleString('tr-TR')}</p>
          <p className="text-xs text-slate-500">
            {gorunum.sirasi}. / {gorunum.katilimciSayisi}
          </p>
        </div>
        {!bagli && <span className="rozet bg-rose-100 text-rose-700">○</span>}
      </div>

      {hata && <p className="uyari-hata">{hata}</p>}

      {durum === 'Lobi' && (
        <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
          <p className="text-6xl">✅</p>
          <h1 className="mt-3 text-2xl font-black text-slate-800">Hoş geldin {gorunum.takmaAd}!</h1>
          <p className="mt-1 text-slate-600">Lobiye katıldın, hostun başlatması bekleniyor...</p>
          <p className="mt-6 animate-pulse font-semibold text-fuchsia-600">
            Lobide {gorunum.katilimciSayisi} kişi var
          </p>
        </div>
      )}

      {durum === 'Iptal' && (
        <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
          <p className="text-6xl">🚪</p>
          <h1 className="mt-3 text-2xl font-black text-slate-800">Lobi kapatıldı</h1>
          <p className="mt-1 mb-5 text-slate-600">Host oyunu başlatmadan lobiyi kapattı.</p>
          <Link to="/katil" onClick={ayril} className="buton-vurgu">
            Başka bir koda katıl
          </Link>
        </div>
      )}

      {durum === 'SoruAktif' && soru && (
        <>
          <div className="kart flex items-center gap-4 p-4">
            <Sayac kalanMs={kalanMs} toplamSaniye={soru.sureSaniye} />
            <div className="min-w-0">
              <p className="text-xs font-bold text-violet-600">
                Soru {soru.soruNo}/{soru.toplamSoru} · ⭐ {soru.puan}
              </p>
              <h2 className="text-lg font-black text-slate-800">{soru.metin}</h2>
            </div>
          </div>
          {cevabim ? (
            <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
              <p className="text-6xl">🤞</p>
              <h2 className="mt-3 text-2xl font-black text-slate-800">Cevabın alındı!</h2>
              <p className="text-slate-600">Diğerlerini bekliyoruz...</p>
            </div>
          ) : sureDoldu ? (
            <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
              <p className="text-6xl">⌛</p>
              <h2 className="mt-3 text-2xl font-black text-slate-800">Süre doldu</h2>
            </div>
          ) : (
            <div className="grid flex-1 grid-cols-2 gap-3">
              {soru.secenekler.map((s, i) => {
                const stil = SECENEK_STILLERI[i % 4]
                return (
                  <button
                    key={s.id}
                    disabled={gonderiliyor}
                    onClick={() => sec(s.id)}
                    className={`flex min-h-28 flex-col items-center justify-center gap-1 rounded-2xl p-4 text-white shadow-lg transition active:scale-95 ${stil.renk}`}
                  >
                    <span className="text-3xl">{stil.sekil}</span>
                    <span className="text-lg font-bold">{s.metin}</span>
                  </button>
                )
              })}
            </div>
          )}
        </>
      )}

      {durum === 'SoruSonucu' && soru && (
        <>
          <div
            className={`flex flex-col items-center justify-center rounded-3xl p-8 text-center text-white shadow-xl ${
              cevabim?.dogruMu ? 'bg-gradient-to-br from-emerald-400 to-teal-500' : 'bg-gradient-to-br from-rose-400 to-pink-500'
            }`}
          >
            <p className="text-6xl">{cevabim?.dogruMu ? '🎉' : cevabim ? '😬' : '⌛'}</p>
            <h2 className="mt-2 text-3xl font-black">
              {cevabim?.dogruMu ? 'Doğru!' : cevabim ? 'Yanlış' : 'Cevap vermedin'}
            </h2>
            {cevabim?.dogruMu && <p className="mt-1 text-2xl font-black">+{cevabim.puan} puan</p>}
            <p className="mt-3 rounded-full bg-white/25 px-4 py-1 font-bold">
              Doğru cevap: {soru.secenekler.find((s) => s.dogruMu)?.metin}
            </p>
          </div>
          <div className="kart p-4">
            <h3 className="mb-2 font-bold text-slate-700">🏆 Sıralama</h3>
            <SiralamaListesi siralama={gorunum.siralama.slice(0, 5)} vurgula={katilimci.katilimciId} />
          </div>
        </>
      )}

      {durum === 'Tamamlandi' && (
        <>
          <div className="flex flex-col items-center rounded-3xl bg-gradient-to-br from-violet-600 via-fuchsia-500 to-amber-400 p-8 text-center text-white shadow-xl">
            <p className="text-6xl">{gorunum.sirasi === 1 ? '🏆' : gorunum.sirasi <= 3 ? '🥳' : '👏'}</p>
            <h2 className="mt-2 text-3xl font-black">Oyun bitti!</h2>
            <p className="mt-1 text-xl font-bold">
              {gorunum.sirasi}. oldun · {gorunum.toplamPuan.toLocaleString('tr-TR')} puan
            </p>
          </div>
          <div className="kart p-4">
            <SiralamaListesi siralama={gorunum.siralama} vurgula={katilimci.katilimciId} />
          </div>
          <Link to="/katil" onClick={ayril} className="buton-vurgu mx-auto">
            🎮 Yeni oyuna katıl
          </Link>
        </>
      )}
    </div>
  )
}
