import { useEffect, useState, type FormEvent } from 'react'
import { oturumuGetir } from '../kullanici/oturum'
import { NOT_RENKLERI, notEkle, notGuncelle, notlariListele, notSil, type NotItem, type NotRengi } from './notApi'

const BOS = { baslik: '', icerik: '', renk: 'sari' as NotRengi, sabitlendi: false }

/** Notlarim: yapiskan notlar (not defteri). Ekle, duzenle, renk sec, sabitle, sil. */
export default function NotlarSayfasi() {
  const kullaniciId = oturumuGetir()?.kullaniciId ?? ''
  const [notlar, setNotlar] = useState<NotItem[] | null>(null)
  const [form, setForm] = useState(BOS)
  const [duzenlenenId, setDuzenlenenId] = useState<string | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yenilemeSayaci, setYenilemeSayaci] = useState(0)
  const yenile = () => setYenilemeSayaci((n) => n + 1)

  useEffect(() => {
    if (!kullaniciId) return
    let aktif = true
    notlariListele(kullaniciId)
      .then((v) => aktif && setNotlar(v))
      .catch((err) => aktif && setHata(err instanceof Error ? err.message : 'Notlar yüklenemedi.'))
    return () => {
      aktif = false
    }
  }, [kullaniciId, yenilemeSayaci])

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setHata(null)
    try {
      const istek = { ...form, kullaniciId }
      if (duzenlenenId) await notGuncelle(duzenlenenId, istek)
      else await notEkle(istek)
      setForm(BOS)
      setDuzenlenenId(null)
      yenile()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Not kaydedilemedi.')
    }
  }

  function duzenle(n: NotItem) {
    setDuzenlenenId(n.id)
    setForm({ baslik: n.baslik, icerik: n.icerik, renk: n.renk, sabitlendi: n.sabitlendi })
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function sabitle(n: NotItem) {
    await notGuncelle(n.id, { kullaniciId, baslik: n.baslik, icerik: n.icerik, renk: n.renk, sabitlendi: !n.sabitlendi })
    yenile()
  }

  async function sil(n: NotItem) {
    if (!confirm(`"${n.baslik}" notu silinsin mi?`)) return
    await notSil(n.id, kullaniciId)
    if (duzenlenenId === n.id) {
      setDuzenlenenId(null)
      setForm(BOS)
    }
    yenile()
  }

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-6">
      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">📝 Notlarım</h1>
        <p className="mt-1 text-slate-600">Quiz fikirlerini, soru taslaklarını ve hatırlatmalarını buraya not al.</p>
      </div>

      <form onSubmit={kaydet} className={`kart space-y-3 p-5 ${duzenlenenId ? 'ring-4 ring-amber-200' : ''}`}>
        <input
          value={form.baslik}
          maxLength={200}
          onChange={(e) => setForm({ ...form, baslik: e.target.value })}
          placeholder="Başlık"
          className="girdi mt-0 font-bold"
        />
        <textarea
          required
          rows={3}
          maxLength={5000}
          value={form.icerik}
          onChange={(e) => setForm({ ...form, icerik: e.target.value })}
          placeholder="Notunu yaz..."
          className="girdi"
        />
        <div className="flex flex-wrap items-center gap-3">
          <div className="flex gap-1.5" role="radiogroup" aria-label="Not rengi">
            {(Object.keys(NOT_RENKLERI) as NotRengi[]).map((r) => (
              <button
                key={r}
                type="button"
                aria-label={r}
                aria-checked={form.renk === r}
                role="radio"
                onClick={() => setForm({ ...form, renk: r })}
                className={`h-7 w-7 rounded-full ${NOT_RENKLERI[r].nokta} transition ${
                  form.renk === r ? 'ring-4 ring-violet-400 ring-offset-2' : 'hover:scale-110'
                }`}
              />
            ))}
          </div>
          <label className="flex items-center gap-1.5 text-sm font-semibold text-slate-600">
            <input
              type="checkbox"
              checked={form.sabitlendi}
              onChange={(e) => setForm({ ...form, sabitlendi: e.target.checked })}
              className="accent-violet-600"
            />
            📌 Sabitle
          </label>
          <div className="ml-auto flex gap-2">
            {duzenlenenId && (
              <button
                type="button"
                onClick={() => {
                  setDuzenlenenId(null)
                  setForm(BOS)
                }}
                className="buton-hayalet"
              >
                Vazgeç
              </button>
            )}
            <button className="buton-birincil">{duzenlenenId ? 'Kaydet' : '+ Not Ekle'}</button>
          </div>
        </div>
      </form>

      {hata && <p className="uyari-hata">{hata}</p>}
      {notlar === null && !hata && <p className="text-slate-500">Yükleniyor...</p>}
      {notlar?.length === 0 && <p className="text-center text-slate-500">Henüz notun yok. İlk notunu yukarıdan ekle ✨</p>}

      <div className="columns-1 gap-4 sm:columns-2 lg:columns-3">
        {notlar?.map((n) => (
          <article
            key={n.id}
            className={`mb-4 break-inside-avoid rounded-2xl border-2 p-4 shadow-md transition hover:-rotate-1 hover:shadow-lg ${NOT_RENKLERI[n.renk].kart}`}
          >
            <div className="flex items-start gap-2">
              <h2 className="flex-1 font-black text-slate-800">{n.baslik}</h2>
              {n.sabitlendi && <span title="Sabitlendi">📌</span>}
            </div>
            <p className="mt-2 whitespace-pre-wrap text-sm text-slate-700">{n.icerik}</p>
            <div className="mt-3 flex items-center gap-1 text-xs">
              <span className="flex-1 text-slate-500">
                {new Date(n.guncellenmeTarihi ?? n.olusturulmaTarihi).toLocaleString('tr-TR', {
                  dateStyle: 'short',
                  timeStyle: 'short',
                })}
              </span>
              <button
                onClick={() => sabitle(n)}
                title={n.sabitlendi ? 'Sabitlemeyi kaldır' : 'Sabitle'}
                aria-pressed={n.sabitlendi}
                className={`rounded-lg px-2 py-1 font-bold hover:bg-white/60 ${n.sabitlendi ? 'bg-white/70' : 'opacity-50'}`}
              >
                📌
              </button>
              <button onClick={() => duzenle(n)} className="rounded-lg px-2 py-1 font-bold hover:bg-white/60">
                ✏️
              </button>
              <button onClick={() => sil(n)} className="rounded-lg px-2 py-1 font-bold text-rose-600 hover:bg-white/60">
                🗑️
              </button>
            </div>
          </article>
        ))}
      </div>
    </div>
  )
}
