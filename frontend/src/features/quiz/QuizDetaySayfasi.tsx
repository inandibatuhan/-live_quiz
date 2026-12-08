import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import SoruEkleFormu from '../soru/SoruEkleFormu'
import { SECENEK_RENKLERI } from '../soru/tipler'
import { quizDetayGetir } from './quizApi'
import { PUANLAMA_ETIKETLERI, type QuizDetay } from './tipler'

/** Quiz detay: sorular sirali listelenir, dogru secenek vurgulanir, altta Soru Ekle formu. */
export default function QuizDetaySayfasi() {
  const { quizId = '' } = useParams()
  const [quiz, setQuiz] = useState<QuizDetay | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  // Soru eklenince artirilir; useEffect bunu gorup detayi yeniden ceker
  const [yenilemeSayaci, setYenilemeSayaci] = useState(0)

  useEffect(() => {
    let aktif = true
    quizDetayGetir(quizId)
      .then((veri) => {
        if (!aktif) return
        setQuiz(veri)
        setHata(null)
      })
      .catch((err) => aktif && setHata(err instanceof Error ? err.message : 'Quiz yüklenemedi.'))
    return () => {
      aktif = false
    }
  }, [quizId, yenilemeSayaci])

  if (hata && !quiz) {
    return (
      <div className="max-w-3xl mx-auto p-6 space-y-4">
        <Link to="/quizler" className="text-sm text-indigo-600 hover:underline">← Quizlerim</Link>
        <div role="alert" className="p-4 rounded-xl bg-rose-50 border border-rose-200 text-rose-800">{hata}</div>
      </div>
    )
  }

  if (!quiz) return <p className="max-w-3xl mx-auto p-6 text-slate-500">Yükleniyor...</p>

  return (
    <div className="max-w-3xl mx-auto p-6 space-y-6">
      <Link to="/quizler" className="text-sm text-indigo-600 hover:underline">← Quizlerim</Link>

      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">{quiz.baslik}</h1>
        {quiz.aciklama && <p className="mt-1 text-slate-600">{quiz.aciklama}</p>}
        <p className="mt-2 text-xs text-slate-500">
          {PUANLAMA_ETIKETLERI[quiz.varsayilanPuanlamaTuru]} · Varsayılan süre {quiz.varsayilanSureSaniye} sn ·{' '}
          {quiz.sorular.length} soru
        </p>
      </div>

      {quiz.sorular.length === 0 ? (
        <div className="p-8 text-center bg-white rounded-2xl border border-dashed border-slate-300 text-slate-500">
          Bu quizde henüz soru yok. Aşağıdaki formdan ilk soruyu ekleyin.
        </div>
      ) : (
        <ol className="space-y-4">
          {quiz.sorular.map((soru) => (
            <li key={soru.id} className="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
              <div className="flex items-start justify-between gap-4">
                <h2 className="font-semibold text-slate-800 whitespace-pre-wrap">
                  {soru.sira}. {soru.metin}
                </h2>
                <span className="shrink-0 text-xs text-slate-500">
                  {soru.sureSaniye} sn · {soru.puan} puan
                </span>
              </div>
              <ul className="mt-3 grid grid-cols-1 sm:grid-cols-2 gap-2">
                {soru.secenekler.map((secenek, i) => (
                  <li
                    key={secenek.id}
                    className={`flex items-center gap-2 rounded-lg px-3 py-2 text-sm border ${
                      secenek.dogruMu
                        ? 'border-emerald-500 bg-emerald-50 font-semibold text-emerald-800'
                        : 'border-slate-200 text-slate-700'
                    }`}
                  >
                    <span className={`w-2.5 h-2.5 rounded-full ${SECENEK_RENKLERI[i % SECENEK_RENKLERI.length]}`} />
                    {secenek.metin}
                    {secenek.dogruMu && <span className="ml-auto">✔ Doğru</span>}
                  </li>
                ))}
              </ul>
            </li>
          ))}
        </ol>
      )}

      <SoruEkleFormu quizId={quiz.id} varsayilanSure={quiz.varsayilanSureSaniye} onEklendi={() => setYenilemeSayaci((n) => n + 1)}
      />
    </div>
  )
}
