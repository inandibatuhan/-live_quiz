import { useState } from 'react'
import { Link, Navigate, useParams } from 'react-router-dom'
import { useGeriSayim } from '../canli/canliHooklari'
import { cevapGonder } from './oyunApi'
import { useOyunDurumu } from './oyunHooklari'
import { Sayac, SecenekKutusu } from './OyunParcalar'
import { cevabiGetir, cevabiKaydet, oyuncuyuGetir, type CevapSonuc } from './tipler'

/** Oyuncunun ekrani (uyelik gerekmez). Durumu 2 sn'de bir sorgular, soru degisince yeni soruyu acar. */
export default function OyuncuOyunSayfasi() {
  const { oturumId = '' } = useParams()
  const [oyuncu] = useState(oyuncuyuGetir)
  const { durum, bitis, hata } = useOyunDurumu(oyuncu?.oturumId === oturumId ? oturumId : undefined)
  const kalanMs = useGeriSayim(bitis)

  // Verilen cevap, sorunun oturumSorusuId'sine gore tutulur: soru degisince ekran kendiliginden sifirlanir
  const [cevaplar, setCevaplar] = useState<Record<string, { secenekId: string; sonuc: CevapSonuc }>>({})
  const [gonderiliyor, setGonderiliyor] = useState(false)
  const [cevapHatasi, setCevapHatasi] = useState<string | null>(null)
  const [toplamPuan, setToplamPuan] = useState<number | null>(null)

  // Katilmadan gelindiyse (veya baska oturumun bilgisi varsa) katilma sayfasina
  if (!oyuncu || oyuncu.oturumId !== oturumId) return <Navigate to="/katil" replace />

  if (!durum) {
    return (
      <div className="mx-auto max-w-md space-y-3 p-6 text-center">
        {hata ? <p className="uyari-hata">{hata}</p> : <p className="text-slate-500">Bağlanılıyor...</p>}
      </div>
    )
  }

  if (durum.durum === 'Tamamlandi') return <Navigate to={`/oturumlar/${oturumId}/sonuc`} replace />

  const soru = durum.aktifSoru
  // Bu soruya verilen cevap: once bu sayfada verilen, yoksa (sayfa yenilendiyse) sessionStorage'daki
  const cevabim = soru ? (cevaplar[soru.oturumSorusuId] ?? cevabiGetir(soru.oturumSorusuId)) : null
  const sureDoldu = soru !== null && bitis !== null && kalanMs === 0

  async function sec(secenekId: string) {
    if (!oyuncu || !soru || gonderiliyor) return
    setGonderiliyor(true)
    setCevapHatasi(null)
    try {
      const sonuc = await cevapGonder(oturumId, { oturumKatilimcisiId: oyuncu.katilimciId, secenekId })
      cevabiKaydet(soru.oturumSorusuId, secenekId, sonuc)
      setCevaplar((onceki) => ({ ...onceki, [soru.oturumSorusuId]: { secenekId, sonuc } }))
      setToplamPuan(sonuc.toplamPuan)
    } catch (err) {
      setCevapHatasi(err instanceof Error ? err.message : 'Cevap gönderilemedi.')
    } finally {
      setGonderiliyor(false)
    }
  }

  return (
    <div className="mx-auto flex min-h-[calc(100vh-65px)] max-w-2xl flex-col gap-4 p-4">
      {/* Ust bilgi */}
      <div className="kart flex items-center gap-3 px-4 py-3">
        <span className="flex h-10 w-10 items-center justify-center rounded-full bg-linear-to-br from-amber-300 to-orange-400 font-black text-amber-950">
          {oyuncu.takmaAd[0]?.toLocaleUpperCase('tr-TR')}
        </span>
        <div className="min-w-0 flex-1">
          <p className="truncate font-black text-slate-800">{oyuncu.takmaAd}</p>
          <p className="truncate text-xs text-slate-500">{durum.quizBasligi}</p>
        </div>
        {toplamPuan !== null && (
          <p className="font-black tabular-nums text-violet-700">{toplamPuan.toLocaleString('tr-TR')} puan</p>
        )}
      </div>

      {hata && <p className="uyari-hata">{hata}</p>}

      {durum.durum === 'Lobi' && (
        <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
          <p className="text-6xl">✅</p>
          <h1 className="mt-3 text-2xl font-black text-slate-800">Hoş geldin {oyuncu.takmaAd}!</h1>
          <p className="mt-1 text-slate-600">Hostun quizi başlatması bekleniyor...</p>
          <p className="mt-6 animate-pulse font-semibold text-fuchsia-600">Lobide {durum.toplamKatilimciSayisi} kişi var</p>
        </div>
      )}

      {durum.durum === 'Iptal' && (
        <div className="kart flex flex-1 flex-col items-center justify-center p-8 text-center">
          <p className="text-6xl">🚪</p>
          <h1 className="mt-3 text-2xl font-black text-slate-800">Lobi kapatıldı</h1>
          <p className="mt-1 mb-5 text-slate-600">Host oyunu başlatmadan lobiyi kapattı.</p>
          <Link to="/katil" className="buton-vurgu">Başka bir koda katıl</Link>
        </div>
      )}

      {durum.durum === 'SoruAktif' && soru && (
        <>
          <div className="kart flex items-center gap-4 p-4">
            <Sayac kalanMs={kalanMs} toplamSaniye={soru.sureSaniye} />
            <div className="min-w-0">
              <p className="text-xs font-bold text-violet-600">
                Soru {durum.aktifSoruSirasi} / {durum.toplamSoruSayisi} · ⭐ {soru.puan}
              </p>
              <h2 className="text-lg font-black text-slate-800">{soru.metin}</h2>
            </div>
          </div>

          {/* Cevap verilince veya sure dolunca butonlar kilitlenir */}
          <div className="grid grid-cols-2 gap-3">
            {soru.secenekler.map((s, i) => (
              <SecenekKutusu
                key={s.id}
                secenek={s}
                sira={i}
                onSec={() => sec(s.id)}
                kilitli={gonderiliyor || cevabim !== null || sureDoldu}
                secildi={cevabim?.secenekId === s.id}
              />
            ))}
          </div>

          {cevapHatasi && <p className="uyari-hata">{cevapHatasi}</p>}

          {cevabim ? (
            <div
              className={`rounded-3xl p-6 text-center text-white shadow-xl ${
                cevabim.sonuc.dogruMu ? 'bg-linear-to-br from-emerald-400 to-teal-500' : 'bg-linear-to-br from-rose-400 to-pink-500'
              }`}
            >
              <p className="text-5xl">{cevabim.sonuc.dogruMu ? '🎉' : '😬'}</p>
              <h2 className="mt-1 text-3xl font-black">{cevabim.sonuc.dogruMu ? 'Doğru!' : 'Yanlış'}</h2>
              <p className="mt-1 font-bold">Kazanılan puan: {cevabim.sonuc.kazanilanPuan}</p>
              <p className="mt-2 text-sm opacity-90">Sıradaki soru bekleniyor...</p>
            </div>
          ) : (
            sureDoldu && (
              <div className="kart p-6 text-center">
                <p className="text-5xl">⌛</p>
                <h2 className="mt-1 text-2xl font-black text-slate-800">Süre doldu</h2>
              </div>
            )
          )}
        </>
      )}
    </div>
  )
}
