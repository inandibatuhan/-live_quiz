import { useState, type FormEvent, type ReactNode } from 'react'
import {
  KLASOR_RENKLERI,
  klasorEkle,
  klasorGuncelle,
  klasorSil,
  type KlasorItem,
  type KlasorRengi,
  type KlasorSecimi,
  type KlasorTuru,
} from './klasorApi'

interface Props {
  tur: KlasorTuru
  klasorler: KlasorItem[]
  secili: KlasorSecimi
  onSec: (secim: KlasorSecimi) => void
  /** Klasor eklendi/silindi/degisti: ust bilesen listeyi yeniler */
  onDegisti: () => void
  toplamSayi: number
  klasorsuzSayi: number
}

const RENKLER = Object.keys(KLASOR_RENKLERI) as KlasorRengi[]

/** Soldaki klasor listesi: Tumu, Klasorsuz ve kullanicinin klasorleri. Ekle, yeniden adlandir, sil. */
export default function KlasorPaneli({ tur, klasorler, secili, onSec, onDegisti, toplamSayi, klasorsuzSayi }: Props) {
  const [form, setForm] = useState<{ id: string | null; ad: string; renk: KlasorRengi } | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    if (!form || !form.ad.trim()) return
    setHata(null)
    try {
      const mevcut = klasorler.find((k) => k.id === form.id)
      const sonuc = mevcut ? await klasorGuncelle(mevcut, form.ad, form.renk) : await klasorEkle(tur, form.ad, form.renk)
      setForm(null)
      onDegisti()
      if (!mevcut) onSec(sonuc.id)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Klasör kaydedilemedi.')
    }
  }

  async function sil(k: KlasorItem) {
    if (!confirm(`"${k.ad}" klasörü silinsin mi? İçindeki ${k.kayitSayisi} kayıt silinmez, "Klasörsüz"e taşınır.`)) return
    await klasorSil(k.id)
    if (secili === k.id) onSec('tumu')
    onDegisti()
  }

  const satir = (anahtar: KlasorSecimi, ikon: ReactNode, ad: string, sayi: number, k?: KlasorItem) => (
    <li key={anahtar} className="group relative">
      <button
        onClick={() => onSec(anahtar)}
        className={`flex w-full items-center gap-2 rounded-xl px-3 py-2 text-left text-sm font-bold transition ${
          secili === anahtar
            ? 'bg-gradient-to-r from-violet-600 to-fuchsia-500 text-white shadow'
            : 'text-slate-600 hover:bg-violet-100'
        }`}
      >
        {ikon}
        <span className="flex-1 truncate">{ad}</span>
        <span className={`rounded-full px-2 text-xs ${secili === anahtar ? 'bg-white/25' : 'bg-violet-100 text-violet-700'}`}>
          {sayi}
        </span>
      </button>
      {k && (
        <span className="absolute right-10 top-1/2 hidden -translate-y-1/2 gap-0.5 group-hover:flex">
          <button
            title="Yeniden adlandır"
            onClick={() => setForm({ id: k.id, ad: k.ad, renk: k.renk })}
            className="rounded-md bg-white/90 px-1 text-xs shadow"
          >
            ✏️
          </button>
          <button title="Sil" onClick={() => sil(k)} className="rounded-md bg-white/90 px-1 text-xs shadow">
            🗑️
          </button>
        </span>
      )}
    </li>
  )

  return (
    <aside className="kart h-fit p-3 lg:sticky lg:top-20">
      <p className="px-2 pb-2 text-xs font-black uppercase tracking-wider text-slate-400">📁 Klasörler</p>
      <ul className="space-y-1">
        {satir('tumu', <span>🗂️</span>, 'Tümü', toplamSayi)}
        {satir('klasorsuz', <span>📄</span>, 'Klasörsüz', klasorsuzSayi)}
        {klasorler.map((k) =>
          satir(k.id, <span className={`h-3 w-3 shrink-0 rounded-full ${KLASOR_RENKLERI[k.renk].nokta}`} />, k.ad, k.kayitSayisi, k),
        )}
      </ul>

      {form ? (
        <form onSubmit={kaydet} className="mt-3 space-y-2 rounded-xl bg-violet-50 p-2">
          <input
            autoFocus
            maxLength={60}
            value={form.ad}
            onChange={(e) => setForm({ ...form, ad: e.target.value })}
            placeholder="Klasör adı"
            className="girdi mt-0 py-1.5 text-sm"
          />
          <div className="flex justify-between">
            {RENKLER.map((r) => (
              <button
                type="button"
                key={r}
                aria-label={r}
                onClick={() => setForm({ ...form, renk: r })}
                className={`h-5 w-5 rounded-full ${KLASOR_RENKLERI[r].nokta} ${form.renk === r ? 'ring-2 ring-violet-500 ring-offset-1' : ''}`}
              />
            ))}
          </div>
          {hata && <p className="text-xs font-semibold text-rose-600">{hata}</p>}
          <div className="flex gap-1">
            <button type="button" onClick={() => setForm(null)} className="buton-hayalet flex-1 px-2 py-1 text-xs">
              Vazgeç
            </button>
            <button className="buton-birincil flex-1 px-2 py-1 text-xs">{form.id ? 'Kaydet' : 'Oluştur'}</button>
          </div>
        </form>
      ) : (
        <button
          onClick={() => {
            setHata(null)
            setForm({ id: null, ad: '', renk: 'mor' })
          }}
          className="mt-3 w-full rounded-xl border-2 border-dashed border-violet-200 py-2 text-sm font-bold text-violet-600 hover:bg-violet-50"
        >
          + Yeni klasör
        </button>
      )}
    </aside>
  )
}
