import { useState, type FormEvent } from 'react'
import { kayitOl } from './kullaniciApi'
import type { KayitIstegi } from './tipler'

const BOS_FORM: KayitIstegi = { ad: '', soyad: '', email: '', sifre: '' }

const ALANLAR: { ad: keyof KayitIstegi; etiket: string; tip: string }[] = [
  { ad: 'ad', etiket: 'Ad', tip: 'text' },
  { ad: 'soyad', etiket: 'Soyad', tip: 'text' },
  { ad: 'email', etiket: 'E-posta', tip: 'email' },
  { ad: 'sifre', etiket: 'Sifre (en az 6 karakter)', tip: 'password' },
]

export default function KayitSayfasi() {
  const [form, setForm] = useState<KayitIstegi>(BOS_FORM)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [mesaj, setMesaj] = useState<{ tur: 'basari' | 'hata'; metin: string } | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setMesaj(null)
    try {
      const sonuc = await kayitOl(form)
      setMesaj({ tur: 'basari', metin: sonuc.mesaj })
      setForm(BOS_FORM)
    } catch (hata) {
      setMesaj({
        tur: 'hata',
        metin: hata instanceof Error ? hata.message : 'Kayit sirasinda hata olustu',
      })
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <main className="min-h-screen flex items-center justify-center bg-slate-100 p-4">
      <form
        onSubmit={gonder}
        className="w-full max-w-md bg-white rounded-2xl shadow-lg p-8 space-y-4"
      >
        <h1 className="text-2xl font-bold text-slate-800">Live Quiz - Kayit Ol</h1>

        {ALANLAR.map(({ ad, etiket, tip }) => (
          <label key={ad} className="block">
            <span className="text-sm font-medium text-slate-700">{etiket}</span>
            <input
              type={tip}
              required
              minLength={ad === 'sifre' ? 6 : undefined}
              value={form[ad]}
              onChange={(e) => setForm({ ...form, [ad]: e.target.value })}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            />
          </label>
        ))}

        {mesaj && (
          <p
            role="alert"
            className={
              mesaj.tur === 'basari'
                ? 'rounded-lg bg-green-50 text-green-700 px-3 py-2 text-sm'
                : 'rounded-lg bg-red-50 text-red-700 px-3 py-2 text-sm'
            }
          >
            {mesaj.metin}
          </p>
        )}

        <button
          type="submit"
          disabled={yukleniyor}
          className="w-full rounded-lg bg-indigo-600 py-2.5 font-semibold text-white hover:bg-indigo-700 disabled:opacity-60"
        >
          {yukleniyor ? 'Kaydediliyor...' : 'Kayit Ol'}
        </button>
      </form>
    </main>
  )
}
