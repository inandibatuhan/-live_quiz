import { useRef, useState, type FormEvent, type KeyboardEvent } from 'react'
import type { KlasorItem } from '../klasor/klasorApi'
import { NOT_RENKLERI, type NotItem, type NotKaydetIstegi, type NotRengi } from './notApi'

interface Props {
  klasorler: KlasorItem[]
  /** Duzenlenen not; yoksa yeni not */
  not?: NotItem
  varsayilanKlasorId: string | null
  onKaydet: (istek: Omit<NotKaydetIstegi, 'kullaniciId'>) => Promise<void>
  onIptal?: () => void
}

interface TaslakMadde {
  anahtar: number
  metin: string
  tamamlandi: boolean
}

let sayac = 0
const yeniMadde = (metin = '', tamamlandi = false): TaslakMadde => ({ anahtar: ++sayac, metin, tamamlandi })

/** Not yazma alani: Metin veya kutucuklu Liste modu, renk, klasor ve sabitleme. */
export default function NotDuzenleyici({ klasorler, not, varsayilanKlasorId, onKaydet, onIptal }: Props) {
  const [baslik, setBaslik] = useState(not?.baslik ?? '')
  const [icerik, setIcerik] = useState(not?.icerik ?? '')
  const [renk, setRenk] = useState<NotRengi>(not?.renk ?? 'sari')
  const [sabitlendi, setSabitlendi] = useState(not?.sabitlendi ?? false)
  const [klasorId, setKlasorId] = useState<string>(not?.klasorId ?? varsayilanKlasorId ?? '')
  const [listeModu, setListeModu] = useState((not?.maddeler.length ?? 0) > 0)
  const [maddeler, setMaddeler] = useState<TaslakMadde[]>(
    not?.maddeler.length ? not.maddeler.map((m) => yeniMadde(m.metin, m.tamamlandi)) : [yeniMadde()],
  )
  const [hata, setHata] = useState<string | null>(null)
  const [kaydediliyor, setKaydediliyor] = useState(false)
  const girdiler = useRef(new Map<number, HTMLInputElement>())

  function maddeDegistir(anahtar: number, alan: Partial<TaslakMadde>) {
    setMaddeler((m) => m.map((x) => (x.anahtar === anahtar ? { ...x, ...alan } : x)))
  }

  function maddeEkle(sonraki?: number) {
    const yeni = yeniMadde()
    setMaddeler((m) => {
      const i = sonraki === undefined ? m.length : m.findIndex((x) => x.anahtar === sonraki) + 1
      return [...m.slice(0, i), yeni, ...m.slice(i)]
    })
    setTimeout(() => girdiler.current.get(yeni.anahtar)?.focus())
  }

  function maddeSil(anahtar: number) {
    setMaddeler((m) => (m.length > 1 ? m.filter((x) => x.anahtar !== anahtar) : [yeniMadde()]))
  }

  function maddeTus(e: KeyboardEvent<HTMLInputElement>, m: TaslakMadde) {
    // Enter: alta yeni madde. Bos maddede Backspace: maddeyi sil
    if (e.key === 'Enter') {
      e.preventDefault()
      maddeEkle(m.anahtar)
    } else if (e.key === 'Backspace' && m.metin === '' && maddeler.length > 1) {
      e.preventDefault()
      const i = maddeler.findIndex((x) => x.anahtar === m.anahtar)
      maddeSil(m.anahtar)
      const onceki = maddeler[i - 1]
      if (onceki) setTimeout(() => girdiler.current.get(onceki.anahtar)?.focus())
    }
  }

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setHata(null)
    const doluMaddeler = listeModu ? maddeler.filter((m) => m.metin.trim()) : []
    if (!icerik.trim() && doluMaddeler.length === 0) {
      setHata(listeModu ? 'En az bir madde yaz.' : 'Notunu yaz.')
      return
    }
    setKaydediliyor(true)
    try {
      await onKaydet({
        baslik,
        icerik: listeModu ? '' : icerik,
        renk,
        sabitlendi,
        klasorId: klasorId || null,
        maddeler: doluMaddeler.map((m) => ({ metin: m.metin, tamamlandi: m.tamamlandi })),
      })
      if (!not) {
        setBaslik('')
        setIcerik('')
        setMaddeler([yeniMadde()])
        setSabitlendi(false)
      }
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Not kaydedilemedi.')
    } finally {
      setKaydediliyor(false)
    }
  }

  return (
    <form onSubmit={gonder} className={`kart space-y-3 p-5 ${not ? 'ring-4 ring-amber-200' : ''}`}>
      <div className="flex flex-wrap items-center gap-2">
        <input
          value={baslik}
          maxLength={200}
          onChange={(e) => setBaslik(e.target.value)}
          placeholder={not ? 'Başlık' : '✨ Yeni not başlığı'}
          className="girdi mt-0 flex-1 font-bold"
        />
        {/* Metin / Liste modu */}
        <div className="flex rounded-xl bg-violet-100 p-1 text-sm font-bold" role="tablist">
          {[
            { liste: false, ad: '📝 Metin' },
            { liste: true, ad: '☑️ Liste' },
          ].map((s) => (
            <button
              key={s.ad}
              type="button"
              role="tab"
              aria-selected={listeModu === s.liste}
              onClick={() => {
                // Metinden listeye gecerken satirlar maddeye donusur (ve tersi)
                if (s.liste && !listeModu && icerik.trim()) {
                  setMaddeler(icerik.split('\n').filter((x) => x.trim()).map((x) => yeniMadde(x.replace(/^[-*•]\s*/, ''))))
                } else if (!s.liste && listeModu && !icerik.trim()) {
                  setIcerik(maddeler.filter((m) => m.metin.trim()).map((m) => `- ${m.metin}`).join('\n'))
                }
                setListeModu(s.liste)
              }}
              className={`rounded-lg px-3 py-1.5 transition ${listeModu === s.liste ? 'bg-white text-violet-700 shadow' : 'text-violet-500'}`}
            >
              {s.ad}
            </button>
          ))}
        </div>
      </div>

      {listeModu ? (
        <ul className="space-y-1.5">
          {maddeler.map((m) => (
            <li key={m.anahtar} className="group flex items-center gap-2">
              <input
                type="checkbox"
                checked={m.tamamlandi}
                onChange={(e) => maddeDegistir(m.anahtar, { tamamlandi: e.target.checked })}
                className="h-5 w-5 shrink-0 accent-emerald-600"
                aria-label="Tamamlandı"
              />
              <input
                ref={(el) => {
                  if (el) girdiler.current.set(m.anahtar, el)
                  else girdiler.current.delete(m.anahtar)
                }}
                value={m.metin}
                maxLength={500}
                onChange={(e) => maddeDegistir(m.anahtar, { metin: e.target.value })}
                onKeyDown={(e) => maddeTus(e, m)}
                placeholder="Liste maddesi"
                className={`flex-1 rounded-lg border-b-2 border-transparent bg-transparent px-1 py-1 outline-none focus:border-fuchsia-300 ${
                  m.tamamlandi ? 'text-slate-400 line-through' : 'text-slate-800'
                }`}
              />
              <button
                type="button"
                onClick={() => maddeSil(m.anahtar)}
                className="px-1 text-slate-300 opacity-0 transition hover:text-rose-500 group-hover:opacity-100 focus:opacity-100"
                aria-label="Maddeyi sil"
              >
                ✕
              </button>
            </li>
          ))}
          <li>
            <button type="button" onClick={() => maddeEkle()} className="pl-7 text-sm font-bold text-violet-600 hover:underline">
              + Madde ekle
            </button>
            <span className="ml-2 text-xs text-slate-400">(Enter ile de eklenir)</span>
          </li>
        </ul>
      ) : (
        <textarea
          rows={3}
          maxLength={5000}
          value={icerik}
          onChange={(e) => setIcerik(e.target.value)}
          placeholder="Notunu yaz..."
          className="girdi"
        />
      )}

      <div className="flex flex-wrap items-center gap-3">
        <div className="flex gap-1.5" role="radiogroup" aria-label="Not rengi">
          {(Object.keys(NOT_RENKLERI) as NotRengi[]).map((r) => (
            <button
              key={r}
              type="button"
              aria-label={r}
              aria-checked={renk === r}
              role="radio"
              onClick={() => setRenk(r)}
              className={`h-7 w-7 rounded-full ${NOT_RENKLERI[r].nokta} transition ${
                renk === r ? 'ring-4 ring-violet-400 ring-offset-2' : 'hover:scale-110'
              }`}
            />
          ))}
        </div>
        <select
          value={klasorId}
          onChange={(e) => setKlasorId(e.target.value)}
          className="girdi mt-0 w-auto py-1.5 text-sm"
          aria-label="Klasör"
        >
          <option value="">📄 Klasörsüz</option>
          {klasorler.map((k) => (
            <option key={k.id} value={k.id}>
              📁 {k.ad}
            </option>
          ))}
        </select>
        <label className="flex items-center gap-1.5 text-sm font-semibold text-slate-600">
          <input type="checkbox" checked={sabitlendi} onChange={(e) => setSabitlendi(e.target.checked)} className="accent-violet-600" />
          📌 Sabitle
        </label>
        <div className="ml-auto flex gap-2">
          {onIptal && (
            <button type="button" onClick={onIptal} className="buton-hayalet">
              Vazgeç
            </button>
          )}
          <button disabled={kaydediliyor} className="buton-birincil">
            {kaydediliyor ? 'Kaydediliyor...' : not ? 'Kaydet' : '+ Not Ekle'}
          </button>
        </div>
      </div>
      {hata && <p className="uyari-hata">{hata}</p>}
    </form>
  )
}
