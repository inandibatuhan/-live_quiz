import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import KlasorPaneli from '../klasor/KlasorPaneli'
import { KLASOR_RENKLERI, useKlasorler, type KlasorSecimi } from '../klasor/klasorApi'
import { VERI_DEGISTI } from '../asistan/asistanApi'
import { oturumuGetir } from '../kullanici/oturum'
import { quizleriListele } from '../quiz/quizApi'
import type { QuizItem } from '../quiz/tipler'
import { soruDeposu, topluKopyala, topluSil, topluTasi } from './soruApi'
import { SECENEK_RENKLERI, type SoruDeposuItem } from './tipler'

/**
 * Soru Deposu: tum sorular kutucuklu liste halinde. Soldan klasor sec, kutucuklarla
 * birden fazla soru sec; secilenleri klasore tasi, bir quize kopyala veya sil.
 */
export default function SoruDeposuSayfasi() {
  const kullaniciId = oturumuGetir()?.kullaniciId ?? ''
  const [ara, setAra] = useState('')
  const [liste, setListe] = useState<SoruDeposuItem[] | null>(null)
  const [quizler, setQuizler] = useState<QuizItem[]>([])
  const [klasorSecimi, setKlasorSecimi] = useState<KlasorSecimi>('tumu')
  const [secili, setSecili] = useState<Set<string>>(new Set())
  const [acik, setAcik] = useState<Set<string>>(new Set())
  const [mesaj, setMesaj] = useState<{ tur: 'basari' | 'hata'; metin: string } | null>(null)
  const [mesgul, setMesgul] = useState(false)
  const [sayac, setSayac] = useState(0)
  const { klasorler, yenile: klasorleriYenile } = useKlasorler('Soru')

  const yenile = () => {
    setSayac((n) => n + 1)
    klasorleriYenile()
  }

  useEffect(() => {
    const dinle = () => setSayac((n) => n + 1)
    window.addEventListener(VERI_DEGISTI, dinle)
    return () => window.removeEventListener(VERI_DEGISTI, dinle)
  }, [])

  useEffect(() => {
    if (kullaniciId) quizleriListele(kullaniciId).then(setQuizler).catch(() => {})
  }, [kullaniciId])

  useEffect(() => {
    if (!kullaniciId) return
    let aktif = true
    const t = setTimeout(() => {
      soruDeposu(kullaniciId, ara)
        .then((v) => aktif && setListe(v))
        .catch((err) => aktif && setMesaj({ tur: 'hata', metin: err instanceof Error ? err.message : 'Yüklenemedi.' }))
    }, 250)
    return () => {
      aktif = false
      clearTimeout(t)
    }
  }, [ara, kullaniciId, sayac])

  // Secili klasore gore filtrelenmis liste
  const gorunen = useMemo(
    () =>
      (liste ?? []).filter(({ soru }) =>
        klasorSecimi === 'tumu' ? true : klasorSecimi === 'klasorsuz' ? !soru.klasorId : soru.klasorId === klasorSecimi,
      ),
    [liste, klasorSecimi],
  )
  const gorunenSecili = gorunen.filter((k) => secili.has(k.soru.id))
  const hepsiSecili = gorunen.length > 0 && gorunenSecili.length === gorunen.length
  const klasorAdi = (id: string | null) => klasorler.find((k) => k.id === id)

  function sec(id: string) {
    setSecili((s) => {
      const yeni = new Set(s)
      if (yeni.has(id)) yeni.delete(id)
      else yeni.add(id)
      return yeni
    })
  }

  function hepsiniSec() {
    setSecili(hepsiSecili ? new Set() : new Set(gorunen.map((k) => k.soru.id)))
  }

  function ac(id: string) {
    setAcik((s) => {
      const yeni = new Set(s)
      if (yeni.has(id)) yeni.delete(id)
      else yeni.add(id)
      return yeni
    })
  }

  async function topluIslem(fn: () => Promise<{ mesaj: string }>, secimiTemizle = true) {
    setMesgul(true)
    setMesaj(null)
    try {
      const sonuc = await fn()
      setMesaj({ tur: 'basari', metin: `✔ ${sonuc.mesaj}` })
      if (secimiTemizle) setSecili(new Set())
      yenile()
    } catch (err) {
      setMesaj({ tur: 'hata', metin: err instanceof Error ? err.message : 'İşlem başarısız.' })
    } finally {
      setMesgul(false)
    }
  }

  const idler = gorunenSecili.map((k) => k.soru.id)
  const baslik =
    klasorSecimi === 'tumu' ? 'Tüm sorular' : klasorSecimi === 'klasorsuz' ? 'Klasörsüz sorular' : klasorAdi(klasorSecimi)?.ad

  return (
    <div className="mx-auto max-w-6xl space-y-5 p-6">
      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">📦 Soru Deposu</h1>
        <p className="mt-1 text-slate-600">
          Sorularını klasörlerde sakla. Kutucuklarla seç; klasöre taşı, quize kopyala veya sil.
        </p>
      </div>

      <div className="grid gap-5 lg:grid-cols-[230px_1fr]">
        <KlasorPaneli
          tur="Soru"
          klasorler={klasorler}
          secili={klasorSecimi}
          onSec={(s) => {
            setKlasorSecimi(s)
            setSecili(new Set())
          }}
          onDegisti={yenile}
          toplamSayi={liste?.length ?? 0}
          klasorsuzSayi={(liste ?? []).filter((k) => !k.soru.klasorId).length}
        />

        <section className="min-w-0 space-y-3">
          <input value={ara} onChange={(e) => setAra(e.target.value)} placeholder="🔎 Soru metni veya quiz adı ara..." className="girdi mt-0" />

          {mesaj && <p className={mesaj.tur === 'basari' ? 'uyari-basari' : 'uyari-hata'}>{mesaj.metin}</p>}

          {/* Liste basligi + toplu islem cubugu */}
          <div className="kart sticky top-20 z-10 flex flex-wrap items-center gap-2 px-4 py-3">
            <label className="flex items-center gap-2 text-sm font-bold text-slate-700">
              <input
                type="checkbox"
                checked={hepsiSecili}
                ref={(el) => {
                  if (el) el.indeterminate = gorunenSecili.length > 0 && !hepsiSecili
                }}
                onChange={hepsiniSec}
                disabled={gorunen.length === 0}
                className="h-5 w-5 accent-violet-600"
                aria-label="Tümünü seç"
              />
              {baslik} <span className="font-semibold text-slate-400">({gorunen.length})</span>
            </label>

            {gorunenSecili.length > 0 && (
              <div className="ml-auto flex flex-wrap items-center gap-2">
                <span className="rozet bg-fuchsia-100 text-fuchsia-700">{gorunenSecili.length} seçili</span>
                <select
                  disabled={mesgul}
                  value=""
                  onChange={(e) => {
                    const v = e.target.value
                    void topluIslem(() => topluTasi(kullaniciId, idler, v === '-' ? null : v))
                  }}
                  className="girdi mt-0 w-auto py-1.5 text-sm"
                  aria-label="Klasöre taşı"
                >
                  <option value="" disabled>
                    📁 Klasöre taşı...
                  </option>
                  {klasorler.map((k) => (
                    <option key={k.id} value={k.id}>
                      {k.ad}
                    </option>
                  ))}
                  <option value="-">— Klasörden çıkar</option>
                </select>
                <select
                  disabled={mesgul}
                  value=""
                  onChange={(e) => {
                    const hedef = e.target.value
                    void topluIslem(() => topluKopyala(kullaniciId, idler, hedef), false)
                  }}
                  className="girdi mt-0 w-auto py-1.5 text-sm"
                  aria-label="Quize kopyala"
                >
                  <option value="" disabled>
                    📋 Quize kopyala...
                  </option>
                  {quizler.map((q) => (
                    <option key={q.id} value={q.id}>
                      {q.baslik}
                    </option>
                  ))}
                </select>
                <button
                  disabled={mesgul}
                  onClick={() =>
                    confirm(`${gorunenSecili.length} soru silinsin mi? Quizlerinden de kaldırılır.`) &&
                    topluIslem(() => topluSil(kullaniciId, idler))
                  }
                  className="rounded-xl px-3 py-1.5 text-sm font-bold text-rose-600 hover:bg-rose-50"
                >
                  🗑️ Sil
                </button>
                <button onClick={() => setSecili(new Set())} className="buton-hayalet px-2 py-1.5 text-sm">
                  ✕
                </button>
              </div>
            )}
          </div>

          {liste === null && <p className="text-slate-500">Yükleniyor...</p>}
          {liste && gorunen.length === 0 && (
            <div className="kart border-dashed p-10 text-center text-slate-500">
              {ara
                ? 'Aramana uyan soru yok.'
                : klasorSecimi === 'tumu'
                  ? 'Henüz hiç soru yok. Bir quiz oluşturup soru ekle.'
                  : 'Bu klasör boş. Soruları seçip "Klasöre taşı" ile buraya getirebilirsin.'}
            </div>
          )}

          <ul className="space-y-2">
            {gorunen.map(({ soru, quizId, quizBaslik }) => {
              const seciliMi = secili.has(soru.id)
              const acikMi = acik.has(soru.id)
              const klasor = klasorAdi(soru.klasorId)
              return (
                <li
                  key={soru.id}
                  className={`rounded-2xl border-2 bg-white/90 transition ${
                    seciliMi ? 'border-fuchsia-300 bg-fuchsia-50/60 shadow-md' : 'border-violet-100 hover:border-violet-200'
                  }`}
                >
                  <div className="flex items-start gap-3 p-3">
                    <input
                      type="checkbox"
                      checked={seciliMi}
                      onChange={() => sec(soru.id)}
                      className="mt-1 h-5 w-5 shrink-0 accent-fuchsia-600"
                      aria-label={`Seç: ${soru.metin}`}
                    />
                    <button onClick={() => ac(soru.id)} className="min-w-0 flex-1 text-left">
                      <p className="font-semibold text-slate-800">{soru.metin}</p>
                      <div className="mt-1.5 flex flex-wrap gap-1.5">
                        {klasor && <span className={`rozet ${KLASOR_RENKLERI[klasor.renk].rozet}`}>📁 {klasor.ad}</span>}
                        <span className="rozet bg-slate-100 text-slate-600">📚 {quizBaslik}</span>
                        <span className="rozet bg-sky-100 text-sky-700">⏱️ {soru.sureSaniye} sn</span>
                        <span className="rozet bg-amber-100 text-amber-800">⭐ {soru.puan}</span>
                        <span className="rozet bg-violet-100 text-violet-700">{soru.secenekler.length} seçenek</span>
                      </div>
                    </button>
                    <button onClick={() => ac(soru.id)} className="px-1 text-violet-500" aria-label="Ayrıntı">
                      {acikMi ? '▾' : '▸'}
                    </button>
                  </div>
                  {acikMi && (
                    <div className="space-y-2 border-t border-violet-100 px-3 pb-3 pt-2 sm:pl-11">
                      <ul className="grid grid-cols-1 gap-1.5 sm:grid-cols-2">
                        {soru.secenekler.map((s, i) => (
                          <li
                            key={s.id}
                            className={`flex items-center gap-2 rounded-lg border px-3 py-1.5 text-sm ${
                              s.dogruMu ? 'border-emerald-500 bg-emerald-50 font-semibold text-emerald-800' : 'border-violet-100 bg-white'
                            }`}
                          >
                            <span className={`h-2.5 w-2.5 rounded-full ${SECENEK_RENKLERI[i % 4]}`} />
                            {s.metin}
                            {s.dogruMu && <span className="ml-auto">✔ Doğru</span>}
                          </li>
                        ))}
                      </ul>
                      <Link to={`/quizler/${quizId}`} className="baglanti text-sm">
                        Quizde aç / düzenle →
                      </Link>
                    </div>
                  )}
                </li>
              )
            })}
          </ul>
        </section>
      </div>
    </div>
  )
}
