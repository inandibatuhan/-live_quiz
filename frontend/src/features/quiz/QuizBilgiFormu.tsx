import { useState, type FormEvent } from 'react'
import { quizGuncelle } from './quizApi'
import { PUANLAMA_ETIKETLERI, type PuanlamaTuru, type QuizDetay } from './tipler'

interface Props {
  quiz: QuizDetay
  onKaydedildi: () => void
  onIptal: () => void
}

/** Quiz basligi, aciklamasi, varsayilan puanlama ve sure duzenleme */
export default function QuizBilgiFormu({ quiz, onKaydedildi, onIptal }: Props) {
  const [baslik, setBaslik] = useState(quiz.baslik)
  const [aciklama, setAciklama] = useState(quiz.aciklama ?? '')
  const [puanlama, setPuanlama] = useState<PuanlamaTuru>(quiz.varsayilanPuanlamaTuru)
  const [sure, setSure] = useState(quiz.varsayilanSureSaniye)
  const [hata, setHata] = useState<string | null>(null)
  const [kaydediliyor, setKaydediliyor] = useState(false)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setKaydediliyor(true)
    setHata(null)
    try {
      await quizGuncelle(quiz.id, { baslik, aciklama, varsayilanPuanlamaTuru: puanlama, varsayilanSureSaniye: sure })
      onKaydedildi()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Quiz güncellenemedi.')
      setKaydediliyor(false)
    }
  }

  return (
    <form onSubmit={gonder} className="kart p-5 space-y-3 ring-4 ring-amber-200">
      <label className="block">
        <span className="etiket">Başlık *</span>
        <input required maxLength={200} value={baslik} onChange={(e) => setBaslik(e.target.value)} className="girdi" />
      </label>
      <label className="block">
        <span className="etiket">Açıklama</span>
        <textarea maxLength={1000} rows={2} value={aciklama} onChange={(e) => setAciklama(e.target.value)} className="girdi" />
      </label>
      <div className="grid grid-cols-2 gap-3">
        <label className="block">
          <span className="etiket">Puanlama</span>
          <select value={puanlama} onChange={(e) => setPuanlama(e.target.value as PuanlamaTuru)} className="girdi">
            {(Object.keys(PUANLAMA_ETIKETLERI) as PuanlamaTuru[]).map((p) => (
              <option key={p} value={p}>
                {PUANLAMA_ETIKETLERI[p]}
              </option>
            ))}
          </select>
        </label>
        <label className="block">
          <span className="etiket">Varsayılan süre (sn)</span>
          <input type="number" min={5} max={300} value={sure} onChange={(e) => setSure(Number(e.target.value))} className="girdi" />
        </label>
      </div>
      {hata && <p className="uyari-hata">{hata}</p>}
      <div className="flex gap-3">
        <button type="button" onClick={onIptal} className="buton-hayalet flex-1">
          Vazgeç
        </button>
        <button disabled={kaydediliyor} className="buton-birincil flex-[2]">
          {kaydediliyor ? 'Kaydediliyor...' : 'Kaydet'}
        </button>
      </div>
    </form>
  )
}
