import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useVeriDegistiginde } from '../asistan/asistanApi'
import { oturumuGetir } from '../kullanici/oturum'
import { quizleriListele } from './quizApi'
import { PUANLAMA_ETIKETLERI, type QuizItem } from './tipler'

/** Quizlerim: giris yapan kullanicinin quizleri (en yeni en ustte). */
export default function QuizListeSayfasi() {
  const [quizler, setQuizler] = useState<QuizItem[] | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  // Asistan quize soru ekleyince soru sayilari guncellensin
  const [sayac, setSayac] = useState(0)
  useVeriDegistiginde(() => setSayac((n) => n + 1))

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
  }, [sayac])

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-3xl font-extrabold text-slate-800">Quizlerim</h1>
        <Link
          to="/quizler/yeni"
          className="buton-vurgu text-sm"
        >
          ➕ Yeni Quiz Oluştur
        </Link>
      </div>

      {hata && (
        <div role="alert" className="uyari-hata">
          {hata}
        </div>
      )}

      {quizler === null && !hata && <p className="text-slate-500">Yükleniyor...</p>}

      {quizler?.length === 0 && (
        <div className="kart border-dashed border-violet-200 p-10 text-center text-slate-500">
          Henüz quiz oluşturmadınız. <strong>"Yeni Quiz Oluştur"</strong> ile ilk quizinizi hazırlayın.
        </div>
      )}

      {quizler && quizler.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {quizler.map((quiz) => (
            <Link
              key={quiz.id}
              to={`/quizler/${quiz.id}`}
              className="kart block p-5 transition hover:-translate-y-0.5 hover:border-fuchsia-300 hover:shadow-xl"
            >
              <h2 className="text-lg font-bold text-slate-800">{quiz.baslik}</h2>
              <p className="mt-1 text-sm text-slate-600 line-clamp-2">{quiz.aciklama || 'Açıklama yok'}</p>
              <div className="mt-4 flex flex-wrap gap-2 text-xs">
                <span className="rozet bg-violet-100 text-violet-700">
                  {quiz.soruSayisi} soru
                </span>
                <span className="rozet bg-amber-100 text-amber-800">
                  {PUANLAMA_ETIKETLERI[quiz.varsayilanPuanlamaTuru]}
                </span>
                <span className="rozet bg-fuchsia-100 text-fuchsia-700">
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
