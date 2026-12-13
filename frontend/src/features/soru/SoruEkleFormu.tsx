import { useState, type FormEvent } from 'react'
import { soruEkle } from './soruApi'
import { SECENEK_RENKLERI } from './tipler'

const SECENEK_SAYISI = 4

interface Props {
  quizId: string
  varsayilanSure: number
  /** Soru kaydedildikten sonra cagrilir; ust bilesen listeyi yeniler. */
  onEklendi: () => void
}

export default function SoruEkleFormu({ quizId, varsayilanSure, onEklendi }: Props) {
  const [metin, setMetin] = useState('')
  const [sure, setSure] = useState(varsayilanSure)
  const [puan, setPuan] = useState(1000)
  const [secenekler, setSecenekler] = useState<string[]>(Array(SECENEK_SAYISI).fill(''))
  const [dogruIndeks, setDogruIndeks] = useState<number | null>(null)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  function secenekDegistir(indeks: number, deger: string) {
    setSecenekler(secenekler.map((s, i) => (i === indeks ? deger : s)))
  }

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setHata(null)

    // Bos birakilan secenekler gonderilmez (2-4 secenek kurali backend'de kontrol edilir)
    const dolular = secenekler
      .map((s, i) => ({ metin: s.trim(), dogruMu: i === dogruIndeks }))
      .filter((s) => s.metin !== '')

    setKaydediliyor(true)
    try {
      await soruEkle(quizId, { metin, sureSaniye: sure, puan, secenekler: dolular })
      // Formu temizle, listeyi yenile
      setMetin('')
      setSecenekler(Array(SECENEK_SAYISI).fill(''))
      setDogruIndeks(null)
      onEklendi()
    } catch (err) {
      // Backend'in is kurali mesajlari (ornegin "Tam olarak bir dogru secenek...") burada gosterilir
      setHata(err instanceof Error ? err.message : 'Soru eklenemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <form onSubmit={gonder} className="kart p-6 space-y-4">
      <h2 className="text-xl font-bold text-slate-800">➕ Soru Ekle (Çoktan Seçmeli)</h2>

      <label className="block">
        <span className="etiket">Soru metni *</span>
        <textarea
          required
          maxLength={4000}
          rows={3}
          value={metin}
          onChange={(e) => setMetin(e.target.value)}
          className="girdi"
        />
      </label>

      <div className="grid grid-cols-2 gap-4">
        <label className="block">
          <span className="etiket">Süre (sn)</span>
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
        <label className="block">
          <span className="etiket">Puan</span>
          <input
            type="number"
            required
            min={1}
            max={10000}
            value={puan}
            onChange={(e) => setPuan(Number(e.target.value))}
            className="girdi"
          />
        </label>
      </div>

      <fieldset className="space-y-2">
        <legend className="text-sm font-medium text-slate-700 mb-1">
          Seçenekler (en az 2) — doğru olanı işaretleyin
        </legend>
        {secenekler.map((secenek, i) => (
          <div key={i} className="flex items-center gap-3">
            <span className={`w-3 h-8 rounded ${SECENEK_RENKLERI[i]}`} aria-hidden />
            <input
              type="radio"
              name="dogruSecenek"
              aria-label={`${i + 1}. seçenek doğru`}
              checked={dogruIndeks === i}
              onChange={() => setDogruIndeks(i)}
              className="w-4 h-4 accent-emerald-600"
            />
            <input
              maxLength={500}
              placeholder={`${i + 1}. seçenek`}
              value={secenek}
              onChange={(e) => secenekDegistir(i, e.target.value)}
              className="girdi mt-0"
            />
          </div>
        ))}
      </fieldset>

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
        {kaydediliyor ? 'Kaydediliyor...' : 'Soruyu Ekle'}
      </button>
    </form>
  )
}
