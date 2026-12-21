import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { oturumSonuclariniGetir } from './oyunApi'
import { Podyum } from './OyunParcalar'
import { MADALYA, oyuncuyuGetir, type OturumSonuc } from './tipler'

/** Herkese acik sonuc ekrani: liderlik tablosu ve her soru icin istatistik. */
export default function SonucSayfasi() {
  const { oturumId = '' } = useParams()
  const [sonuc, setSonuc] = useState<OturumSonuc | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  // Bu sekmede oynayan oyuncu varsa tabloda vurgulanir
  const [oyuncu] = useState(oyuncuyuGetir)
  const benimId = oyuncu?.oturumId === oturumId ? oyuncu.katilimciId : null
  const girisYapmis = oturumuGetir() !== null

  const getir = useCallback(() => {
    oturumSonuclariniGetir(oturumId)
      .then((veri) => {
        setSonuc(veri)
        setHata(null)
      })
      .catch((err) => setHata(err instanceof Error ? err.message : 'Sonuçlar yüklenemedi.'))
  }, [oturumId])

  useEffect(() => {
    getir()
  }, [getir])

  if (!sonuc) {
    return (
      <div className="mx-auto max-w-3xl p-6">
        {hata ? <p className="uyari-hata">{hata}</p> : <p className="text-slate-500">Sonuçlar yükleniyor...</p>}
      </div>
    )
  }

  const { siralama, soruIstatistikleri } = sonuc
  const benimSiram = siralama.find((s) => s.katilimciId === benimId)

  return (
    <div className="mx-auto max-w-4xl space-y-5 p-6">
      <div className="flex flex-col items-center rounded-3xl bg-linear-to-br from-violet-600 via-fuchsia-500 to-amber-400 p-8 text-center text-white shadow-xl">
        <p className="text-5xl">🏆</p>
        <h1 className="mt-2 text-3xl font-black">{sonuc.durum === 'Tamamlandi' ? 'Oyun bitti!' : 'Ara sonuçlar'}</h1>
        <p className="mt-1 font-bold opacity-90">{sonuc.quizBasligi}</p>
        {benimSiram && (
          <p className="mt-3 rounded-full bg-white/25 px-4 py-1 text-lg font-black">
            {benimSiram.sira}. oldun · {benimSiram.toplamPuan.toLocaleString('tr-TR')} puan
          </p>
        )}
      </div>

      {sonuc.durum !== 'Tamamlandi' && (
        <div className="flex items-center justify-between rounded-2xl bg-amber-50 px-4 py-3 text-sm font-semibold text-amber-800">
          Oyun henüz bitmedi; tablo şu ana kadarki cevaplara göre.
          <button onClick={getir} className="buton-hayalet px-3 py-1 text-sm">🔄 Yenile</button>
        </div>
      )}

      {/* LIDERLIK TABLOSU */}
      <section className="kart space-y-5 p-5">
        <h2 className="text-xl font-black text-slate-800">🏅 Sıralama</h2>
        {siralama.length > 0 && (
          <div className="mx-auto max-w-md">
            <Podyum siralama={siralama} />
          </div>
        )}
        {siralama.length === 0 ? (
          <p className="text-center text-slate-500">Katılımcı yok.</p>
        ) : (
          <table className="w-full text-left">
            <thead className="text-xs uppercase text-slate-500">
              <tr>
                <th className="w-14 py-2">Sıra</th>
                <th>Takma ad</th>
                <th className="text-center">Doğru</th>
                <th className="text-right">Puan</th>
              </tr>
            </thead>
            <tbody>
              {siralama.map((s) => (
                <tr
                  key={s.katilimciId}
                  className={`border-t border-violet-100 font-bold ${
                    s.katilimciId === benimId ? 'bg-amber-100' : s.sira <= 3 ? 'bg-violet-50' : ''
                  }`}
                >
                  <td className="py-2 pl-2 text-lg">{MADALYA[s.sira - 1] ?? `${s.sira}.`}</td>
                  <td className="truncate text-slate-800">
                    {s.takmaAd}
                    {s.katilimciId === benimId && <span className="rozet ml-2 bg-amber-300 text-amber-900">Sen</span>}
                  </td>
                  <td className="text-center text-slate-600">
                    {s.dogruSayisi} / {soruIstatistikleri.length}
                  </td>
                  <td className="pr-2 text-right tabular-nums text-violet-700">{s.toplamPuan.toLocaleString('tr-TR')}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      {/* SORU ISTATISTIKLERI */}
      <section className="kart space-y-4 p-5">
        <h2 className="text-xl font-black text-slate-800">📊 Soru İstatistikleri</h2>
        {soruIstatistikleri.length === 0 && <p className="text-slate-500">Henüz soru sorulmadı.</p>}
        {soruIstatistikleri.map((soru) => (
          <div key={soru.soruSirasi} className="space-y-3 rounded-2xl border border-violet-100 p-4">
            <div className="flex flex-wrap items-baseline justify-between gap-2">
              <h3 className="font-bold text-slate-800">
                {soru.soruSirasi}. {soru.metin}
              </h3>
              <span className="text-sm font-bold text-emerald-700">
                %{soru.dogruOraniYuzde} doğru ({soru.dogruSayisi} / {soru.toplamCevap})
              </span>
            </div>
            {/* Dogru orani */}
            <div className="h-3 overflow-hidden rounded-full bg-slate-100">
              <div className="h-full rounded-full bg-emerald-500" style={{ width: `${soru.dogruOraniYuzde}%` }} />
            </div>
            {/* Secenek dagilimi */}
            <ul className="space-y-1.5">
              {soru.secenekDagilimi.map((s) => (
                <li key={s.secenekId} className="flex items-center gap-3 text-sm">
                  <span className={`w-40 truncate font-semibold sm:w-56 ${s.dogruMu ? 'text-emerald-700' : 'text-slate-600'}`}>
                    {s.dogruMu ? '✔ ' : ''}
                    {s.metin}
                  </span>
                  <div className="h-2.5 flex-1 overflow-hidden rounded-full bg-slate-100">
                    <div
                      className={`h-full rounded-full ${s.dogruMu ? 'bg-emerald-400' : 'bg-violet-300'}`}
                      style={{ width: `${s.yuzde}%` }}
                    />
                  </div>
                  <span className="w-16 text-right tabular-nums text-slate-500">
                    {s.secilmeSayisi} kişi
                  </span>
                </li>
              ))}
            </ul>
          </div>
        ))}
      </section>

      <div className="text-center">
        {girisYapmis && !benimId ? (
          <Link to="/quizler" className="buton-birincil">← Quizlerime dön</Link>
        ) : (
          <Link to="/katil" className="buton-vurgu">🎮 Yeni oyuna katıl</Link>
        )}
      </div>
    </div>
  )
}
