import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { quizleriListele } from '../quiz/quizApi'
import type { QuizItem } from '../quiz/tipler'
import { soruDeposu, soruKopyala } from './soruApi'
import { SECENEK_RENKLERI, type SoruDeposuItem } from './tipler'

/** Soru Deposu: tum quizlerindeki sorular tek yerde; ara, cevaplari gor, baska quize kopyala. */
export default function SoruDeposuSayfasi() {
  const [ara, setAra] = useState('')
  const [liste, setListe] = useState<SoruDeposuItem[] | null>(null)
  const [quizler, setQuizler] = useState<QuizItem[]>([])
  const [acikId, setAcikId] = useState<string | null>(null)
  const [mesaj, setMesaj] = useState<{ tur: 'basari' | 'hata'; metin: string } | null>(null)

  useEffect(() => {
    const kullanici = oturumuGetir()
    if (!kullanici) return
    quizleriListele(kullanici.kullaniciId).then(setQuizler).catch(() => {})
  }, [])

  useEffect(() => {
    const kullanici = oturumuGetir()
    if (!kullanici) return
    let aktif = true
    const t = setTimeout(() => {
      soruDeposu(kullanici.kullaniciId, ara)
        .then((v) => aktif && setListe(v))
        .catch((err) => aktif && setMesaj({ tur: 'hata', metin: err instanceof Error ? err.message : 'Yüklenemedi.' }))
    }, 250)
    return () => {
      aktif = false
      clearTimeout(t)
    }
  }, [ara])

  async function kopyala(soruId: string, hedefQuizId: string) {
    if (!hedefQuizId) return
    try {
      await soruKopyala(hedefQuizId, soruId)
      const hedef = quizler.find((q) => q.id === hedefQuizId)
      setMesaj({ tur: 'basari', metin: `Soru "${hedef?.baslik}" quizine kopyalandı ✔` })
    } catch (err) {
      setMesaj({ tur: 'hata', metin: err instanceof Error ? err.message : 'Kopyalanamadı.' })
    }
  }

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-5">
      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">📦 Soru Deposu</h1>
        <p className="mt-1 text-slate-600">
          Tüm quizlerindeki sorular burada. Ara, cevaplarına göz at, istediğini başka bir quize kopyala.
        </p>
      </div>

      <input value={ara} onChange={(e) => setAra(e.target.value)} placeholder="🔎 Soru metni veya quiz adı ara..." className="girdi" />

      {mesaj && <p className={mesaj.tur === 'basari' ? 'uyari-basari' : 'uyari-hata'}>{mesaj.metin}</p>}
      {liste === null && <p className="text-slate-500">Yükleniyor...</p>}
      {liste?.length === 0 && (
        <div className="kart border-dashed p-10 text-center text-slate-500">
          {ara ? 'Aramana uyan soru yok.' : 'Henüz hiç soru yok. Bir quiz oluşturup soru ekle.'}
        </div>
      )}

      <p className="text-sm font-semibold text-slate-500">{liste && liste.length > 0 && `${liste.length} soru`}</p>
      <ul className="space-y-3">
        {liste?.map(({ soru, quizId, quizBaslik }) => {
          const acik = acikId === soru.id
          return (
            <li key={soru.id} className="kart p-4">
              <button onClick={() => setAcikId(acik ? null : soru.id)} className="flex w-full items-start gap-3 text-left">
                <span className="mt-0.5 text-violet-500">{acik ? '▾' : '▸'}</span>
                <div className="min-w-0 flex-1">
                  <p className="font-semibold text-slate-800">{soru.metin}</p>
                  <div className="mt-1.5 flex flex-wrap gap-1.5">
                    <span className="rozet bg-fuchsia-100 text-fuchsia-700">📚 {quizBaslik}</span>
                    <span className="rozet bg-sky-100 text-sky-700">⏱️ {soru.sureSaniye} sn</span>
                    <span className="rozet bg-amber-100 text-amber-800">⭐ {soru.puan} puan</span>
                  </div>
                </div>
              </button>

              {acik && (
                <div className="mt-3 space-y-3 border-t border-violet-100 pt-3">
                  <ul className="grid grid-cols-1 gap-2 sm:grid-cols-2">
                    {soru.secenekler.map((s, i) => (
                      <li
                        key={s.id}
                        className={`flex items-center gap-2 rounded-lg border px-3 py-2 text-sm ${
                          s.dogruMu ? 'border-emerald-500 bg-emerald-50 font-semibold text-emerald-800' : 'border-violet-100'
                        }`}
                      >
                        <span className={`h-2.5 w-2.5 rounded-full ${SECENEK_RENKLERI[i % 4]}`} />
                        {s.metin}
                        {s.dogruMu && <span className="ml-auto">✔</span>}
                      </li>
                    ))}
                  </ul>
                  <div className="flex flex-wrap items-center gap-2">
                    <select
                      defaultValue=""
                      onChange={(e) => {
                        void kopyala(soru.id, e.target.value)
                        e.target.value = ''
                      }}
                      className="girdi mt-0 w-auto flex-1"
                      aria-label="Kopyalanacak quiz"
                    >
                      <option value="" disabled>
                        📋 Başka bir quize kopyala...
                      </option>
                      {quizler
                        .filter((q) => q.id !== quizId)
                        .map((q) => (
                          <option key={q.id} value={q.id}>
                            {q.baslik}
                          </option>
                        ))}
                    </select>
                    <Link to={`/quizler/${quizId}`} className="buton-hayalet text-sm">
                      Quize git →
                    </Link>
                  </div>
                </div>
              )}
            </li>
          )
        })}
      </ul>
    </div>
  )
}
