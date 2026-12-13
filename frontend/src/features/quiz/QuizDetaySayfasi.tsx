import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { useVeriDegistiginde } from '../asistan/asistanApi'
import { canliBaslat } from '../canli/canliApi'
import { oturumuGetir } from '../kullanici/oturum'
import DepodanEklePaneli from '../soru/DepodanEklePaneli'
import SoruFormu from '../soru/SoruFormu'
import { soruSil } from '../soru/soruApi'
import { SECENEK_RENKLERI } from '../soru/tipler'
import QuizBilgiFormu from './QuizBilgiFormu'
import { quizDetayGetir, quizSil } from './quizApi'
import { PUANLAMA_ETIKETLERI, type QuizDetay } from './tipler'

/**
 * Quiz detay: sorular sirali listelenir (dogru cevap ve puan gorunur), her soru
 * duzenlenip silinebilir; depodan soru eklenebilir; quiz canli baslatilabilir.
 */
export default function QuizDetaySayfasi() {
  const { quizId = '' } = useParams()
  const navigate = useNavigate()
  const [quiz, setQuiz] = useState<QuizDetay | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [islemHatasi, setIslemHatasi] = useState<string | null>(null)
  // Degisiklik olunca artirilir; useEffect bunu gorup detayi yeniden ceker
  const [yenilemeSayaci, setYenilemeSayaci] = useState(0)
  const [duzenlenenSoruId, setDuzenlenenSoruId] = useState<string | null>(null)
  const [bilgiDuzenleniyor, setBilgiDuzenleniyor] = useState(false)
  const [depoAcik, setDepoAcik] = useState(false)
  const [baslatiliyor, setBaslatiliyor] = useState(false)

  const yenile = () => setYenilemeSayaci((n) => n + 1)
  useVeriDegistiginde(yenile)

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

  async function soruyuSil(soruId: string, sira: number) {
    if (!confirm(`${sira}. soru silinsin mi?`)) return
    try {
      await soruSil(quizId, soruId)
      yenile()
    } catch (err) {
      setIslemHatasi(err instanceof Error ? err.message : 'Soru silinemedi.')
    }
  }

  async function quiziSil() {
    if (!quiz || !confirm(`"${quiz.baslik}" quizi silinsin mi?`)) return
    try {
      await quizSil(quiz.id)
      navigate('/quizler', { replace: true })
    } catch (err) {
      setIslemHatasi(err instanceof Error ? err.message : 'Quiz silinemedi.')
    }
  }

  async function canliyiBaslat() {
    const kullanici = oturumuGetir()
    if (!kullanici || !quiz) return
    setBaslatiliyor(true)
    setIslemHatasi(null)
    try {
      const { oturumId } = await canliBaslat(quiz.id, kullanici.kullaniciId)
      navigate(`/canli/${oturumId}`)
    } catch (err) {
      setIslemHatasi(err instanceof Error ? err.message : 'Canlı oturum başlatılamadı.')
      setBaslatiliyor(false)
    }
  }

  if (hata && !quiz) {
    return (
      <div className="max-w-3xl mx-auto p-6 space-y-4">
        <Link to="/quizler" className="baglanti text-sm">← Quizlerim</Link>
        <div role="alert" className="uyari-hata">{hata}</div>
      </div>
    )
  }

  if (!quiz) return <p className="max-w-3xl mx-auto p-6 text-slate-500">Yükleniyor...</p>

  const toplamPuan = quiz.sorular.reduce((t, s) => t + s.puan, 0)

  return (
    <div className="max-w-3xl mx-auto p-6 space-y-6">
      <Link to="/quizler" className="baglanti text-sm">← Quizlerim</Link>

      {bilgiDuzenleniyor ? (
        <QuizBilgiFormu
          quiz={quiz}
          onIptal={() => setBilgiDuzenleniyor(false)}
          onKaydedildi={() => {
            setBilgiDuzenleniyor(false)
            yenile()
          }}
        />
      ) : (
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div className="min-w-0">
            <h1 className="text-3xl font-extrabold text-slate-800">{quiz.baslik}</h1>
            {quiz.aciklama && <p className="mt-1 text-slate-600">{quiz.aciklama}</p>}
            <div className="mt-3 flex flex-wrap gap-2">
              <span className="rozet bg-violet-100 text-violet-700">{quiz.sorular.length} soru</span>
              <span className="rozet bg-amber-100 text-amber-800">{PUANLAMA_ETIKETLERI[quiz.varsayilanPuanlamaTuru]}</span>
              <span className="rozet bg-sky-100 text-sky-700">⏱️ {quiz.varsayilanSureSaniye} sn</span>
              <span className="rozet bg-emerald-100 text-emerald-700">⭐ Toplam {toplamPuan.toLocaleString('tr-TR')} puan</span>
            </div>
            <div className="mt-2 flex gap-1 text-sm">
              <button onClick={() => setBilgiDuzenleniyor(true)} className="buton-hayalet px-2 py-1 text-sm">
                ✏️ Düzenle
              </button>
              <button onClick={quiziSil} className="rounded-xl px-2 py-1 font-bold text-rose-600 hover:bg-rose-50">
                🗑️ Sil
              </button>
            </div>
          </div>
          <button
            onClick={canliyiBaslat}
            disabled={baslatiliyor || quiz.sorular.length === 0}
            title={quiz.sorular.length === 0 ? 'Önce en az bir soru ekle' : 'Katılımcılar kodla katılır'}
            className="buton-vurgu px-6 py-3 text-lg"
          >
            {baslatiliyor ? 'Başlatılıyor...' : '🔴 Canlı Başlat'}
          </button>
        </div>
      )}

      {islemHatasi && <div role="alert" className="uyari-hata">{islemHatasi}</div>}

      {quiz.sorular.length === 0 ? (
        <div className="kart border-dashed border-violet-200 p-8 text-center text-slate-500">
          Bu quizde henüz soru yok. Aşağıdaki formdan ilk soruyu ekle ya da depodan getir.
        </div>
      ) : (
        <ol className="space-y-4">
          {quiz.sorular.map((soru) =>
            duzenlenenSoruId === soru.id ? (
              <li key={soru.id}>
                <SoruFormu
                  quizId={quiz.id}
                  varsayilanSure={quiz.varsayilanSureSaniye}
                  duzenlenecek={soru}
                  onIptal={() => setDuzenlenenSoruId(null)}
                  onKaydedildi={() => {
                    setDuzenlenenSoruId(null)
                    yenile()
                  }}
                />
              </li>
            ) : (
              <li key={soru.id} className="kart group p-5">
                <div className="flex items-start justify-between gap-4">
                  <h2 className="font-semibold text-slate-800 whitespace-pre-wrap">
                    {soru.sira}. {soru.metin}
                  </h2>
                  <div className="flex shrink-0 items-center gap-1">
                    <span className="rozet bg-sky-100 text-sky-700">⏱️ {soru.sureSaniye} sn</span>
                    <span className="rozet bg-amber-100 text-amber-800">⭐ {soru.puan}</span>
                  </div>
                </div>
                <ul className="mt-3 grid grid-cols-1 sm:grid-cols-2 gap-2">
                  {soru.secenekler.map((secenek, i) => (
                    <li
                      key={secenek.id}
                      className={`flex items-center gap-2 rounded-lg px-3 py-2 text-sm border ${
                        secenek.dogruMu
                          ? 'border-emerald-500 bg-emerald-50 font-semibold text-emerald-800'
                          : 'border-violet-100 bg-white text-slate-700'
                      }`}
                    >
                      <span className={`w-2.5 h-2.5 rounded-full ${SECENEK_RENKLERI[i % SECENEK_RENKLERI.length]}`} />
                      {secenek.metin}
                      {secenek.dogruMu && <span className="ml-auto">✔ Doğru cevap</span>}
                    </li>
                  ))}
                </ul>
                <div className="mt-3 flex justify-end gap-1 text-sm">
                  <button onClick={() => setDuzenlenenSoruId(soru.id)} className="buton-hayalet px-3 py-1 text-sm">
                    ✏️ Düzenle
                  </button>
                  <button
                    onClick={() => soruyuSil(soru.id, soru.sira)}
                    className="rounded-xl px-3 py-1 font-bold text-rose-600 hover:bg-rose-50"
                  >
                    🗑️ Sil
                  </button>
                </div>
              </li>
            ),
          )}
        </ol>
      )}

      {depoAcik ? (
        <DepodanEklePaneli quizId={quiz.id} onEklendi={yenile} onKapat={() => setDepoAcik(false)} />
      ) : (
        <button
          onClick={() => setDepoAcik(true)}
          className="w-full rounded-2xl border-2 border-dashed border-sky-300 bg-sky-50/70 py-3 font-bold text-sky-700 transition hover:bg-sky-100"
        >
          📦 Soru Deposundan Ekle
        </button>
      )}

      <SoruFormu quizId={quiz.id} varsayilanSure={quiz.varsayilanSureSaniye} onKaydedildi={yenile} />
    </div>
  )
}
