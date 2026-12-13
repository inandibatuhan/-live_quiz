import { useEffect, useMemo, useState } from 'react'
import KlasorPaneli from '../klasor/KlasorPaneli'
import { KLASOR_RENKLERI, useKlasorler, type KlasorSecimi } from '../klasor/klasorApi'
import { VERI_DEGISTI } from '../asistan/asistanApi'
import { oturumuGetir } from '../kullanici/oturum'
import NotDuzenleyici from './NotDuzenleyici'
import { NOT_RENKLERI, istegeCevir, maddeIsaretle, notEkle, notGuncelle, notlariListele, notSil, type NotItem } from './notApi'

type Gorunum = 'kart' | 'liste'
const GORUNUM_ANAHTARI = 'notGorunumu'

const tarih = (n: NotItem) =>
  new Date(n.guncellenmeTarihi ?? n.olusturulmaTarihi).toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' })

/** Notlarim: klasorlu not defteri. Metin veya kutucuklu liste notlari; kart veya liste gorunumu. */
export default function NotlarSayfasi() {
  const kullaniciId = oturumuGetir()?.kullaniciId ?? ''
  const [notlar, setNotlar] = useState<NotItem[] | null>(null)
  const [duzenlenenId, setDuzenlenenId] = useState<string | null>(null)
  const [klasorSecimi, setKlasorSecimi] = useState<KlasorSecimi>('tumu')
  const [gorunum, setGorunum] = useState<Gorunum>(() => (localStorage.getItem(GORUNUM_ANAHTARI) as Gorunum) || 'kart')
  const [ara, setAra] = useState('')
  const [hata, setHata] = useState<string | null>(null)
  const [sayac, setSayac] = useState(0)
  const { klasorler, yenile: klasorleriYenile } = useKlasorler('Not')

  const yenile = () => {
    setSayac((n) => n + 1)
    klasorleriYenile()
  }

  useEffect(() => {
    const dinle = () => setSayac((n) => n + 1)
    window.addEventListener(VERI_DEGISTI, dinle)
    return () => window.removeEventListener(VERI_DEGISTI, dinle)
  }, [])

  useEffect(() => {
    if (!kullaniciId) return
    let aktif = true
    notlariListele(kullaniciId)
      .then((v) => aktif && setNotlar(v))
      .catch((err) => aktif && setHata(err instanceof Error ? err.message : 'Notlar yüklenemedi.'))
    return () => {
      aktif = false
    }
  }, [kullaniciId, sayac])

  function gorunumSec(g: Gorunum) {
    setGorunum(g)
    localStorage.setItem(GORUNUM_ANAHTARI, g)
  }

  const gorunen = useMemo(() => {
    const q = ara.trim().toLocaleLowerCase('tr-TR')
    return (notlar ?? []).filter((n) => {
      const klasorUygun =
        klasorSecimi === 'tumu' ? true : klasorSecimi === 'klasorsuz' ? !n.klasorId : n.klasorId === klasorSecimi
      const metin = [n.baslik, n.icerik, ...n.maddeler.map((m) => m.metin)].join(' ').toLocaleLowerCase('tr-TR')
      return klasorUygun && (!q || metin.includes(q))
    })
  }, [notlar, klasorSecimi, ara])

  // Kutucuga tiklayinca hemen isaretle (once ekranda, sonra sunucuda)
  async function isaretle(n: NotItem, maddeId: string, tamamlandi: boolean) {
    setNotlar((liste) =>
      liste?.map((x) =>
        x.id === n.id ? { ...x, maddeler: x.maddeler.map((m) => (m.id === maddeId ? { ...m, tamamlandi } : m)) } : x,
      ) ?? null,
    )
    try {
      await maddeIsaretle(n.id, maddeId, kullaniciId, tamamlandi)
    } catch {
      yenile()
    }
  }

  async function sabitle(n: NotItem) {
    await notGuncelle(n.id, { ...istegeCevir(n, kullaniciId), sabitlendi: !n.sabitlendi })
    yenile()
  }

  async function sil(n: NotItem) {
    if (!confirm(`"${n.baslik}" notu silinsin mi?`)) return
    await notSil(n.id, kullaniciId)
    if (duzenlenenId === n.id) setDuzenlenenId(null)
    yenile()
  }

  const klasor = (id: string | null) => klasorler.find((k) => k.id === id)
  const varsayilanKlasor = klasorSecimi !== 'tumu' && klasorSecimi !== 'klasorsuz' ? klasorSecimi : null

  const maddeListesi = (n: NotItem, kucuk = false) => (
    <ul className={kucuk ? 'mt-1 space-y-0.5' : 'mt-2 space-y-1'}>
      {n.maddeler.map((m) => (
        <li key={m.id}>
          <label className="flex cursor-pointer items-start gap-2 text-sm">
            <input
              type="checkbox"
              checked={m.tamamlandi}
              onChange={(e) => isaretle(n, m.id, e.target.checked)}
              className="mt-0.5 h-4 w-4 shrink-0 accent-emerald-600"
            />
            <span className={m.tamamlandi ? 'text-slate-400 line-through' : 'text-slate-700'}>{m.metin}</span>
          </label>
        </li>
      ))}
    </ul>
  )

  const ilerleme = (n: NotItem) => {
    if (n.maddeler.length === 0) return null
    const biten = n.maddeler.filter((m) => m.tamamlandi).length
    return (
      <div className="flex items-center gap-2" title={`${biten}/${n.maddeler.length} tamamlandı`}>
        <div className="h-1.5 w-16 overflow-hidden rounded-full bg-black/10">
          <div className="h-full rounded-full bg-emerald-500 transition-all" style={{ width: `${(biten / n.maddeler.length) * 100}%` }} />
        </div>
        <span className="text-xs font-bold text-slate-500">
          {biten}/{n.maddeler.length}
        </span>
      </div>
    )
  }

  const islemler = (n: NotItem) => (
    <>
      <button
        onClick={() => sabitle(n)}
        title={n.sabitlendi ? 'Sabitlemeyi kaldır' : 'Sabitle'}
        aria-pressed={n.sabitlendi}
        className={`rounded-lg px-2 py-1 hover:bg-white/60 ${n.sabitlendi ? 'bg-white/70' : 'opacity-50'}`}
      >
        📌
      </button>
      <button onClick={() => setDuzenlenenId(n.id)} title="Düzenle" className="rounded-lg px-2 py-1 hover:bg-white/60">
        ✏️
      </button>
      <button onClick={() => sil(n)} title="Sil" className="rounded-lg px-2 py-1 hover:bg-white/60">
        🗑️
      </button>
    </>
  )

  const duzenlenen = notlar?.find((n) => n.id === duzenlenenId)

  return (
    <div className="mx-auto max-w-6xl space-y-5 p-6">
      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">📝 Notlarım</h1>
        <p className="mt-1 text-slate-600">Fikirlerini klasörlerde sakla; düz not ya da kutucuklu yapılacaklar listesi yaz.</p>
      </div>

      <div className="grid gap-5 lg:grid-cols-[230px_1fr]">
        <KlasorPaneli
          tur="Not"
          klasorler={klasorler}
          secili={klasorSecimi}
          onSec={setKlasorSecimi}
          onDegisti={yenile}
          toplamSayi={notlar?.length ?? 0}
          klasorsuzSayi={(notlar ?? []).filter((n) => !n.klasorId).length}
        />

        <section className="min-w-0 space-y-4">
          {duzenlenen ? (
            <NotDuzenleyici
              key={duzenlenen.id}
              klasorler={klasorler}
              not={duzenlenen}
              varsayilanKlasorId={null}
              onIptal={() => setDuzenlenenId(null)}
              onKaydet={async (istek) => {
                await notGuncelle(duzenlenen.id, { ...istek, kullaniciId })
                setDuzenlenenId(null)
                yenile()
              }}
            />
          ) : (
            <NotDuzenleyici
              key={`yeni-${varsayilanKlasor ?? ''}`}
              klasorler={klasorler}
              varsayilanKlasorId={varsayilanKlasor}
              onKaydet={async (istek) => {
                await notEkle({ ...istek, kullaniciId })
                yenile()
              }}
            />
          )}

          <div className="flex flex-wrap items-center gap-2">
            <input value={ara} onChange={(e) => setAra(e.target.value)} placeholder="🔎 Notlarda ara..." className="girdi mt-0 flex-1" />
            <div className="flex rounded-xl bg-white/90 p-1 text-sm font-bold shadow-sm" role="tablist" aria-label="Görünüm">
              {(
                [
                  ['kart', '🗂️ Kart'],
                  ['liste', '☰ Liste'],
                ] as const
              ).map(([g, ad]) => (
                <button
                  key={g}
                  role="tab"
                  aria-selected={gorunum === g}
                  onClick={() => gorunumSec(g)}
                  className={`rounded-lg px-3 py-1.5 ${gorunum === g ? 'bg-gradient-to-r from-violet-600 to-fuchsia-500 text-white' : 'text-slate-500'}`}
                >
                  {ad}
                </button>
              ))}
            </div>
          </div>

          {hata && <p className="uyari-hata">{hata}</p>}
          {notlar === null && !hata && <p className="text-slate-500">Yükleniyor...</p>}
          {notlar && gorunen.length === 0 && (
            <p className="kart border-dashed p-8 text-center text-slate-500">
              {ara ? 'Aramana uyan not yok.' : 'Burada henüz not yok. Yukarıdan ilk notunu ekle ✨'}
            </p>
          )}

          {gorunum === 'kart' ? (
            <div className="columns-1 gap-4 sm:columns-2 xl:columns-3">
              {gorunen.map((n) => {
                const k = klasor(n.klasorId)
                return (
                  <article
                    key={n.id}
                    className={`mb-4 break-inside-avoid rounded-2xl border-2 p-4 shadow-md transition hover:shadow-lg ${NOT_RENKLERI[n.renk].kart}`}
                  >
                    <div className="flex items-start gap-2">
                      <h2 className="flex-1 font-black text-slate-800">{n.baslik}</h2>
                      {n.sabitlendi && <span title="Sabitlendi">📌</span>}
                    </div>
                    {n.icerik && <p className="mt-2 whitespace-pre-wrap text-sm text-slate-700">{n.icerik}</p>}
                    {n.maddeler.length > 0 && maddeListesi(n)}
                    <div className="mt-3 flex flex-wrap items-center gap-2">
                      {k && <span className={`rozet ${KLASOR_RENKLERI[k.renk].rozet}`}>📁 {k.ad}</span>}
                      {ilerleme(n)}
                    </div>
                    <div className="mt-2 flex items-center text-xs">
                      <span className="flex-1 text-slate-500">{tarih(n)}</span>
                      {islemler(n)}
                    </div>
                  </article>
                )
              })}
            </div>
          ) : (
            <ul className="kart divide-y divide-violet-100 overflow-hidden">
              {gorunen.map((n) => {
                const k = klasor(n.klasorId)
                return (
                  <li key={n.id} className="flex items-stretch gap-3 bg-white/70 hover:bg-violet-50/60">
                    <span className={`w-1.5 shrink-0 ${NOT_RENKLERI[n.renk].serit}`} aria-hidden />
                    <div className="min-w-0 flex-1 py-3">
                      <div className="flex flex-wrap items-center gap-2">
                        {n.sabitlendi && <span>📌</span>}
                        <h2 className="font-bold text-slate-800">{n.baslik}</h2>
                        {k && <span className={`rozet ${KLASOR_RENKLERI[k.renk].rozet}`}>📁 {k.ad}</span>}
                        {ilerleme(n)}
                      </div>
                      {n.icerik && <p className="mt-0.5 truncate text-sm text-slate-500">{n.icerik.split('\n')[0]}</p>}
                      {n.maddeler.length > 0 && maddeListesi(n, true)}
                    </div>
                    <div className="flex shrink-0 flex-col items-end justify-between py-3 pr-3 text-xs">
                      <span className="text-slate-400">{tarih(n)}</span>
                      <div className="flex">{islemler(n)}</div>
                    </div>
                  </li>
                )
              })}
            </ul>
          )}
        </section>
      </div>
    </div>
  )
}
