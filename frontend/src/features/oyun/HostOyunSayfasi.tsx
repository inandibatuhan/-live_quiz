import { useEffect, useRef, useState } from 'react'
import { Link, Navigate, useParams } from 'react-router-dom'
import { useGeriSayim } from '../canli/canliHooklari'
import { ILERLEME_ETIKETLERI } from '../oturum/tipler'
import { PUANLAMA_ETIKETLERI } from '../quiz/tipler'
import { oyunuBitir, sonrakiSoruyaGec } from './oyunApi'
import { useOyunDurumu } from './oyunHooklari'
import { Sayac, SecenekKutusu } from './OyunParcalar'
import type { OyunDurum } from './tipler'

/** Quizi yoneten kisinin (Host) ekrani: soru, sayac, kac kisinin cevapladigi ve "Sonraki Soru". */
export default function HostOyunSayfasi() {
  const { oturumId = '' } = useParams()
  const { durum, bitis, hata, uygula } = useOyunDurumu(oturumId)
  const kalanMs = useGeriSayim(bitis)
  const [mesgul, setMesgul] = useState(false)
  const [islemHatasi, setIslemHatasi] = useState<string | null>(null)

  async function islem(fn: () => Promise<OyunDurum>) {
    setMesgul(true)
    setIslemHatasi(null)
    try {
      uygula(await fn())
    } catch (err) {
      setIslemHatasi(err instanceof Error ? err.message : 'İşlem başarısız.')
      setTimeout(() => setIslemHatasi(null), 4000) // ekran zaten 2 sn'de bir guncelleniyor
    } finally {
      setMesgul(false)
    }
  }

  // Zamanli modda sayac 0 olunca otomatik sonraki soruya gecilir (her soru icin bir kez)
  const otomatikGecilenSoru = useRef<string | null>(null)
  const aktifSoruId = durum?.aktifSoru?.oturumSorusuId ?? null
  const sureDoldu = aktifSoruId !== null && bitis !== null && kalanMs === 0
  useEffect(() => {
    if (durum?.ilerlemeTuru !== 'Zamanli' || !sureDoldu || otomatikGecilenSoru.current === aktifSoruId) return
    otomatikGecilenSoru.current = aktifSoruId
    sonrakiSoruyaGec(oturumId, durum.aktifSoruSirasi)
      .then(uygula)
      .catch(() => {}) // basarisiz olursa 2 sn sonraki sorgulama ekrani duzeltir
  }, [durum?.ilerlemeTuru, durum?.aktifSoruSirasi, sureDoldu, aktifSoruId, oturumId, uygula])

  if (!durum) {
    return (
      <div className="mx-auto max-w-3xl p-6">
        {hata ? <p className="uyari-hata">{hata}</p> : <p className="text-slate-500">Oyun yükleniyor...</p>}
      </div>
    )
  }

  // Oyun baslamadiysa lobiye, bittiyse sonuc ekranina git
  if (durum.durum === 'Lobi') return <Navigate to={`/oturumlar/${oturumId}/lobi`} replace />
  if (durum.durum === 'Tamamlandi') return <Navigate to={`/oturumlar/${oturumId}/sonuc`} replace />

  if (durum.durum === 'Iptal') {
    return (
      <div className="mx-auto max-w-3xl p-6">
        <div className="kart p-8 text-center">
          <p className="mb-4 text-lg font-bold text-slate-700">Bu oturum başlamadan kapatıldı.</p>
          <Link to="/quizler" className="buton-birincil">← Quizlerime dön</Link>
        </div>
      </div>
    )
  }

  const soru = durum.aktifSoru
  const sonSoru = durum.aktifSoruSirasi >= durum.toplamSoruSayisi

  return (
    <div className="mx-auto max-w-5xl space-y-5 p-6">
      {/* Ust bar */}
      <div className="flex flex-wrap items-center gap-3">
        <div className="min-w-0 flex-1">
          <p className="text-sm font-semibold text-fuchsia-600">
            🔴 CANLI · {PUANLAMA_ETIKETLERI[durum.puanlamaTuru]} · {ILERLEME_ETIKETLERI[durum.ilerlemeTuru]}
          </p>
          <h1 className="truncate text-2xl font-black text-slate-800">{durum.quizBasligi}</h1>
        </div>
        <button
          disabled={mesgul}
          onClick={() => confirm('Oyun herkes için şimdi bitirilsin mi?') && islem(() => oyunuBitir(oturumId))}
          className="rounded-xl px-3 py-2 text-sm font-bold text-rose-600 hover:bg-rose-50"
        >
          ⏹ Oyunu Bitir
        </button>
      </div>

      {(islemHatasi || hata) && <p role="alert" className="uyari-hata">{islemHatasi ?? hata}</p>}

      {soru && (
        <>
          <div className="kart flex items-center gap-5 p-6">
            <Sayac kalanMs={kalanMs} toplamSaniye={soru.sureSaniye} />
            <div className="min-w-0 flex-1">
              <p className="text-sm font-bold text-violet-600">
                Soru {durum.aktifSoruSirasi} / {durum.toplamSoruSayisi} · ⭐ {soru.puan} puan
              </p>
              <h2 className="text-2xl font-black text-slate-800 sm:text-3xl">{soru.metin}</h2>
            </div>
            <div className="text-center" data-testid="cevaplayan">
              <p className="text-4xl font-black text-fuchsia-600">
                {durum.cevapVerenSayisi} / {durum.toplamKatilimciSayisi}
              </p>
              <p className="text-xs font-semibold text-slate-500">cevapladı</p>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            {soru.secenekler.map((s, i) => (
              <SecenekKutusu key={s.id} secenek={s} sira={i} />
            ))}
          </div>

          <div className="flex flex-wrap items-center justify-end gap-3">
            {sureDoldu && (
              <span className="font-semibold text-slate-500">
                ⌛ Süre doldu{durum.ilerlemeTuru === 'Zamanli' ? ', sonraki soruya geçiliyor...' : ''}
              </span>
            )}
            <button disabled={mesgul} onClick={() => islem(() => sonrakiSoruyaGec(oturumId, durum.aktifSoruSirasi))} className="buton-vurgu px-8 py-3 text-lg">
              {sonSoru ? '🏁 Quizi Bitir' : '⏭ Sonraki Soru'}
            </button>
          </div>
        </>
      )}
    </div>
  )
}
