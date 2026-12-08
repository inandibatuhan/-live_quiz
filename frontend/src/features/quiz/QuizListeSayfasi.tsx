import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { quizleriListele } from './quizApi'
import { PUANLAMA_ETIKETLERI, type QuizItem } from './tipler'

/** Quizlerim: giris yapan kullanicinin quizleri (en yeni en ustte). */
export default function QuizListeSayfasi() {
  const [quizler, setQuizler] = useState<QuizItem[] | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  useEffect(() => {
    const kullanici = oturumuGetir()
    if (!kullanici) return // KorumaliSayfa zaten /giris'e yonlendirir

    let aktif = true
    quizleriListele(kullanici.kullaniciId)
      .then((veri) => aktif && setQuizler(veri))
      .catch((err) => aktif && setHata(err instanceof Error ? err.message : 'Quizler yüklenemedi.'))
    return () => {
      aktif = false
    }
  }, [])

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-3xl font-extrabold text-slate-800">Quizlerim</h1>
        <Link
          to="/quizler/yeni"
          className="px-4 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-semibold rounded-lg text-sm"
        >
          ➕ Yeni Quiz Oluştur
        </Link>
      </div>

      {hata && (
        <div role="alert" className="p-4 rounded-xl bg-rose-50 border border-rose-200 text-rose-800 text-sm">
          {hata}
        </div>
      )}

      {quizler === null && !hata && <p className="text-slate-500">Yükleniyor...</p>}

      {quizler?.length === 0 && (
        <div className="p-10 text-center bg-white rounded-2xl border border-dashed border-slate-300 text-slate-500">
          Henüz quiz oluşturmadınız. <strong>"Yeni Quiz Oluştur"</strong> ile ilk quizinizi hazırlayın.
        </div>
      )}

      {quizler && quizler.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {quizler.map((quiz) => (
            <Link
              key={quiz.id}
              to={`/quizler/${quiz.id}`}
              className="block bg-white p-5 rounded-2xl border border-slate-200 shadow-sm hover:border-indigo-400 hover:shadow-md transition"
            >
              <h2 className="text-lg font-bold text-slate-800">{quiz.baslik}</h2>
              <p className="mt-1 text-sm text-slate-600 line-clamp-2">{quiz.aciklama || 'Açıklama yok'}</p>
              <div className="mt-4 flex flex-wrap gap-2 text-xs">
                <span className="px-2 py-0.5 rounded-full bg-indigo-50 text-indigo-700 font-semibold">
                  {quiz.soruSayisi} soru
                </span>
                <span className="px-2 py-0.5 rounded-full bg-slate-100 text-slate-600">
                  {PUANLAMA_ETIKETLERI[quiz.varsayilanPuanlamaTuru]}
                </span>
                <span className="px-2 py-0.5 rounded-full bg-slate-100 text-slate-600">
                  {new Date(quiz.olusturulmaTarihi).toLocaleDateString('tr-TR')}
                </span>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  )
}
