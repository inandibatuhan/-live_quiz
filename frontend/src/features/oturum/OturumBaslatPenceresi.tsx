import { useEffect, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { oturumuGetir } from '../kullanici/oturum'
import { PUANLAMA_ETIKETLERI, type PuanlamaTuru } from '../quiz/tipler'
import { oturumOlustur } from './oturumApi'
import { ILERLEME_ETIKETLERI, type IlerlemeTuru } from './tipler'

interface Props {
  quizId: string
  varsayilanPuanlama: PuanlamaTuru
  onKapat: () => void
}

/** Puanlama ve ilerleme turu secilir, oturum acilir ve host lobiye gider. */
export default function OturumBaslatPenceresi({ quizId, varsayilanPuanlama, onKapat }: Props) {
  const navigate = useNavigate()
  const [puanlamaTuru, setPuanlamaTuru] = useState<PuanlamaTuru>(varsayilanPuanlama)
  const [ilerlemeTuru, setIlerlemeTuru] = useState<IlerlemeTuru>('Manuel')
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  useEffect(() => {
    const tus = (e: KeyboardEvent) => e.key === 'Escape' && onKapat()
    window.addEventListener('keydown', tus)
    return () => window.removeEventListener('keydown', tus)
  }, [onKapat])

  async function baslat(e: FormEvent) {
    e.preventDefault()
    const kullanici = oturumuGetir()
    if (!kullanici) return
    setYukleniyor(true)
    setHata(null)
    try {
      const oturum = await oturumOlustur({
        quizId,
        hostKullaniciId: kullanici.kullaniciId,
        puanlamaTuru,
        ilerlemeTuru,
      })
      navigate(`/oturumlar/${oturum.id}/lobi`)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Oturum başlatılamadı.')
      setYukleniyor(false)
    }
  }

  return (
    <div
      className="fixed inset-0 z-[60] m-0! flex items-center justify-center bg-slate-900/50 p-4"
      onMouseDown={(e) => e.target === e.currentTarget && onKapat()}
    >
      <form
        onSubmit={baslat}
        role="dialog"
        aria-modal="true"
        aria-label="Oturum başlat"
        className="kart w-full max-w-md space-y-4 bg-white! p-6"
      >
        <h2 className="text-xl font-black text-slate-800">▶ Oturum Başlat</h2>
        <label className="block">
          <span className="etiket">Puanlama</span>
          <select
            autoFocus
            value={puanlamaTuru}
            onChange={(e) => setPuanlamaTuru(e.target.value as PuanlamaTuru)}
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
          <span className="etiket">Sorular arası geçiş</span>
          <select
            value={ilerlemeTuru}
            onChange={(e) => setIlerlemeTuru(e.target.value as IlerlemeTuru)}
            className="girdi"
          >
            {Object.entries(ILERLEME_ETIKETLERI).map(([deger, etiket]) => (
              <option key={deger} value={deger}>
                {etiket}
              </option>
            ))}
          </select>
        </label>
        {hata && <p role="alert" className="uyari-hata">{hata}</p>}
        <div className="flex justify-end gap-2">
          <button type="button" onClick={onKapat} className="buton-hayalet">
            Vazgeç
          </button>
          <button disabled={yukleniyor} className="buton-vurgu">
            {yukleniyor ? 'Açılıyor...' : 'Lobiyi Aç'}
          </button>
        </div>
      </form>
    </div>
  )
}
