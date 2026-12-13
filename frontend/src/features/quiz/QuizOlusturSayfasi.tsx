import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { quizOlustur } from './quizApi'
import { PUANLAMA_ETIKETLERI, type PuanlamaTuru } from './tipler'


export default function QuizOlusturSayfasi() {
  const navigate = useNavigate()
  const [baslik, setBaslik] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [puanlama, setPuanlama] = useState<PuanlamaTuru>('Statik')
  const [sure, setSure] = useState(20)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    const kullanici = oturumuGetir()
    if (!kullanici) return navigate('/giris')

    setKaydediliyor(true)
    setHata(null)
    try {
      const quiz = await quizOlustur({
        kullaniciId: kullanici.kullaniciId,
        baslik,
        aciklama: aciklama || undefined,
        varsayilanPuanlamaTuru: puanlama,
        varsayilanSureSaniye: sure,
      })
      // Kaydedince detay sayfasina git, orada soru eklenir
      navigate(`/quizler/${quiz.id}`)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Quiz oluşturulamadı.')
      setKaydediliyor(false)
    }
  }

  return (
    <div className="max-w-2xl mx-auto p-6 space-y-6">
      <Link to="/quizler" className="baglanti text-sm">
        ← Quizlerim
      </Link>
      <form onSubmit={gonder} className="kart p-6 space-y-4">
        <h1 className="text-2xl font-bold text-slate-800">Yeni Quiz Oluştur</h1>

        <label className="block">
          <span className="etiket">Başlık *</span>
          <input
            required
            maxLength={200}
            value={baslik}
            onChange={(e) => setBaslik(e.target.value)}
            placeholder="Örn: İleri Programlama 2. Hafta"
            className="girdi"
          />
        </label>

        <label className="block">
          <span className="etiket">Açıklama</span>
          <textarea
            maxLength={1000}
            rows={3}
            value={aciklama}
            onChange={(e) => setAciklama(e.target.value)}
            className="girdi"
          />
        </label>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <label className="block">
            <span className="etiket">Puanlama türü</span>
            <select
              value={puanlama}
              onChange={(e) => setPuanlama(e.target.value as PuanlamaTuru)}
              className="girdi"
            >
              {Object.entries(PUANLAMA_ETIKETLERI).map(([deger, etiket]) => (
                <option key={deger} value={deger}>
                  {etiket}
                </option>
              ))}
            </select>
          </label>

          <label className="block">
            <span className="etiket">Varsayılan süre (sn)</span>
            <input
              type="number"
              required
              min={5}
              max={300}
              value={sure}
              onChange={(e) => setSure(Number(e.target.value))}
              className="girdi"
            />
          </label>
        </div>

        {hata && (
          <p role="alert" className="uyari-hata">
            {hata}
          </p>
        )}

        <button
          type="submit"
          disabled={kaydediliyor}
          className="buton-birincil w-full py-3"
        >
          {kaydediliyor ? 'Kaydediliyor...' : 'Quizi Oluştur'}
        </button>
      </form>
    </div>
  )
}
