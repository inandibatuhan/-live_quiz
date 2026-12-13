import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { KLASOR_RENKLERI, useKlasorler } from '../klasor/klasorApi'
import { soruEkle, soruGuncelle } from './soruApi'
import { SECENEK_RENKLERI, type SoruItem } from './tipler'

const SECENEK_SAYISI = 4

interface Props {
  quizId: string
  varsayilanSure: number
  /** Verilirse form "duzenleme" modunda acilir ve bu soruyu gunceller. */
  duzenlenecek?: SoruItem
  /** Kayit basarili olunca cagrilir; ust bilesen listeyi yeniler. */
  onKaydedildi: () => void
  onIptal?: () => void
}

/** Coktan secmeli soru ekleme / duzenleme formu: metin, sure, puan, 2-4 secenek ve dogru cevap. */
export default function SoruFormu({ quizId, varsayilanSure, duzenlenecek, onKaydedildi, onIptal }: Props) {
  const ilkSecenekler = Array.from({ length: SECENEK_SAYISI }, (_, i) => duzenlenecek?.secenekler[i]?.metin ?? '')
  const ilkDogru = duzenlenecek ? duzenlenecek.secenekler.findIndex((s) => s.dogruMu) : -1

  const [metin, setMetin] = useState(duzenlenecek?.metin ?? '')
  const [sure, setSure] = useState(duzenlenecek?.sureSaniye ?? varsayilanSure)
  const [puan, setPuan] = useState(duzenlenecek?.puan ?? 1000)
  const [secenekler, setSecenekler] = useState<string[]>(ilkSecenekler)
  const [dogruIndeks, setDogruIndeks] = useState<number | null>(ilkDogru >= 0 ? ilkDogru : null)
  const [klasorId, setKlasorId] = useState<string>(duzenlenecek?.klasorId ?? '')
  const { klasorler } = useKlasorler('Soru')
  const seciliKlasor = klasorler.find((k) => k.id === klasorId)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  function secenekDegistir(indeks: number, deger: string) {
    setSecenekler(secenekler.map((s, i) => (i === indeks ? deger : s)))
  }

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setHata(null)

    if (dogruIndeks === null || !secenekler[dogruIndeks]?.trim()) {
      setHata('Doğru cevabı işaretle (dolu bir seçenek olmalı).')
      return
    }

    // Bos birakilan secenekler gonderilmez (2-4 secenek kurali backend'de kontrol edilir)
    const dolular = secenekler
      .map((s, i) => ({ metin: s.trim(), dogruMu: i === dogruIndeks }))
      .filter((s) => s.metin !== '')

    const istek = { metin, sureSaniye: sure, puan, secenekler: dolular, klasorId: klasorId || null }
    setKaydediliyor(true)
    try {
      if (duzenlenecek) {
        await soruGuncelle(quizId, duzenlenecek.id, istek)
      } else {
        await soruEkle(quizId, istek)
        setMetin('')
        setSecenekler(Array(SECENEK_SAYISI).fill(''))
        setDogruIndeks(null)
      }
      onKaydedildi()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Soru kaydedilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <form onSubmit={gonder} className={`kart p-6 space-y-4 ${duzenlenecek ? 'ring-4 ring-amber-200' : ''}`}>
      <h2 className="text-xl font-bold text-slate-800">
        {duzenlenecek ? `✏️ ${duzenlenecek.sira}. soruyu düzenle` : '➕ Soru Ekle (Çoktan Seçmeli)'}
      </h2>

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
          <span className="etiket">⏱️ Süre (sn)</span>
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
          <span className="etiket">⭐ Puan</span>
          <input
            type="number"
            required
            min={1}
            max={10000}
            step={50}
            value={puan}
            onChange={(e) => setPuan(Number(e.target.value))}
            className="girdi"
          />
        </label>
      </div>

      <label className="block">
        <span className="etiket">📁 Soru Deposu klasörü</span>
        <div className="flex items-center gap-2">
          {seciliKlasor && <span className={`mt-1 h-4 w-4 shrink-0 rounded-full ${KLASOR_RENKLERI[seciliKlasor.renk].nokta}`} />}
          <select value={klasorId} onChange={(e) => setKlasorId(e.target.value)} className="girdi">
            <option value="">Klasörsüz</option>
            {klasorler.map((k) => (
              <option key={k.id} value={k.id}>
                {k.ad}
              </option>
            ))}
          </select>
        </div>
        <span className="mt-1 block text-xs text-slate-500">
          Soru kaydedilince Soru Deposu'nda bu klasörde saklanır.{' '}
          <Link to="/soru-deposu" className="baglanti">
            Klasörleri yönet
          </Link>
        </span>
      </label>

      <fieldset className="space-y-2">
        <legend className="text-sm font-semibold text-slate-700 mb-1">
          Seçenekler (en az 2) — doğru cevabı işaretle ✔
        </legend>
        {secenekler.map((secenek, i) => (
          <div
            key={i}
            className={`flex items-center gap-3 rounded-xl p-1 transition ${dogruIndeks === i ? 'bg-emerald-50' : ''}`}
          >
            <span className={`w-3 h-8 rounded ${SECENEK_RENKLERI[i]}`} aria-hidden />
            <input
              type="radio"
              name={`dogruSecenek-${duzenlenecek?.id ?? 'yeni'}`}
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

      <div className="flex gap-3">
        {onIptal && (
          <button type="button" onClick={onIptal} className="buton-hayalet flex-1 py-3">
            Vazgeç
          </button>
        )}
        <button type="submit" disabled={kaydediliyor} className="buton-birincil flex-[2] py-3">
          {kaydediliyor ? 'Kaydediliyor...' : duzenlenecek ? 'Değişiklikleri Kaydet' : 'Soruyu Ekle'}
        </button>
      </div>
    </form>
  )
}
