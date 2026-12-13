import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { useKlasorler } from '../klasor/klasorApi'
import { oturumuGetir } from '../kullanici/oturum'
import { notEkle, notlariListele, type NotItem } from '../not/notApi'
import { quizleriListele } from '../quiz/quizApi'
import type { QuizItem } from '../quiz/tipler'
import { soruEkle } from '../soru/soruApi'
import { SECENEK_RENKLERI } from '../soru/tipler'
import {
  anahtarKaydet,
  anahtarSil,
  asistanDurumu,
  notlariOzetle,
  soruUret,
  useVeriDegistiginde,
  veriDegisti,
  type AsistanDurumu,
  type OzetSonucu,
  type OzetUzunlugu,
  type UretilenSoru,
  type Zorluk,
} from './asistanApi'

type Sekme = 'ozet' | 'soru'
type Mesaj = { tur: 'basari' | 'hata'; metin: string } | null

const hataMetni = (err: unknown) => (err instanceof Error ? err.message : 'Bir şeyler ters gitti.')

/** Sag kenardaki yapay zeka asistani: notlari ozetler, ozetten (veya herhangi bir metinden) soru uretir. */
export default function AsistanPaneli() {
  useLocation() // sayfa degisince oturum bilgisi yeniden okunsun
  const kullanici = oturumuGetir()
  const [acik, setAcik] = useState(false)
  const [sekme, setSekme] = useState<Sekme>('ozet')
  const [durum, setDurum] = useState<AsistanDurumu | null>(null)
  const [kaynakMetin, setKaynakMetin] = useState('')
  // Panel her acildiginda artar; sekmeler notlari/quizleri yeniden ceker
  const [acilis, setAcilis] = useState(0)

  const durumKontrol = useCallback(() => {
    asistanDurumu()
      .then(setDurum)
      .catch(() => setDurum({ hazir: false, model: '' }))
  }, [])

  function ac() {
    setAcik(true)
    setAcilis((n) => n + 1)
    // Anahtar sonradan eklenmis olabilir: hazir degilse her acilista yeniden sor
    if (!durum?.hazir) durumKontrol()
  }

  useEffect(() => {
    if (!acik) return
    const tus = (e: KeyboardEvent) => e.key === 'Escape' && setAcik(false)
    window.addEventListener('keydown', tus)
    return () => window.removeEventListener('keydown', tus)
  }, [acik])

  if (!kullanici) return null

  return (
    <>
      {!acik && (
        <button
          onClick={ac}
          className="fixed right-0 top-1/2 z-40 flex -translate-y-1/2 flex-col items-center gap-1 rounded-l-2xl bg-gradient-to-b from-violet-600 to-fuchsia-500 px-2.5 py-4 text-white shadow-xl transition hover:pr-4"
          aria-label="Yapay zeka asistanını aç"
        >
          <span className="text-2xl">🤖</span>
          <span className="text-xs font-bold [writing-mode:vertical-rl]">Asistan</span>
        </button>
      )}

      <aside
        className={`fixed bottom-0 right-0 top-16 z-40 flex w-full max-w-[440px] flex-col border-l-2 border-violet-100 bg-white/95 shadow-2xl backdrop-blur transition-transform duration-300 ${
          acik ? 'translate-x-0' : 'pointer-events-none translate-x-full'
        }`}
        aria-hidden={!acik}
        inert={!acik}
        aria-label="Yapay zeka asistanı"
      >
        <header className="flex items-center gap-3 border-b border-violet-100 bg-gradient-to-r from-violet-600 to-fuchsia-500 px-4 py-3 text-white">
          <span className="text-2xl">🤖</span>
          <div className="flex-1">
            <h2 className="font-black leading-tight">Yapay Zeka Asistanı</h2>
            <p className="text-xs text-white/80">Notlarını özetler, özetten soru üretir</p>
          </div>
          <button onClick={() => setAcik(false)} className="rounded-lg px-2 py-1 text-xl hover:bg-white/20" aria-label="Kapat">
            ✕
          </button>
        </header>

        <div className="flex gap-1 border-b border-violet-100 p-2" role="tablist">
          {(
            [
              ['ozet', '📝 Notları özetle'],
              ['soru', '✨ Soru üret'],
            ] as const
          ).map(([s, ad]) => (
            <button
              key={s}
              role="tab"
              aria-selected={sekme === s}
              onClick={() => setSekme(s)}
              className={`flex-1 rounded-xl px-3 py-2 text-sm font-bold transition ${
                sekme === s ? 'bg-violet-100 text-violet-700' : 'text-slate-500 hover:bg-slate-50'
              }`}
            >
              {ad}
            </button>
          ))}
        </div>

        <div className="flex-1 overflow-y-auto p-4">
          {durum === null && <p className="text-sm text-slate-500">Hazırlanıyor...</p>}
          {durum && !durum.hazir && <AnahtarFormu onKaydedildi={setDurum} onKontrol={durumKontrol} />}
          {/* Panel kapansa da sekmeler bellekte kalir: ozet ve uretilen sorular kaybolmaz */}
          {durum?.hazir && (
            <>
              <div hidden={sekme !== 'ozet'}>
                <OzetSekmesi
                  kullaniciId={kullanici.kullaniciId}
                  acilis={acilis}
                  onSoruUret={(metin) => {
                    setKaynakMetin(metin)
                    setSekme('soru')
                  }}
                />
              </div>
              <div hidden={sekme !== 'soru'}>
                <SoruSekmesi kullaniciId={kullanici.kullaniciId} acilis={acilis} metin={kaynakMetin} setMetin={setKaynakMetin} />
              </div>
              <button
                onClick={() => {
                  if (confirm('Kayıtlı API anahtarı silinsin mi? Yeni bir anahtar girmen gerekecek.'))
                    anahtarSil().then(setDurum).catch(() => durumKontrol())
                }}
                className="mt-6 block w-full text-center text-xs text-slate-400 hover:text-violet-600"
              >
                🔑 API anahtarını değiştir
              </button>
            </>
          )}
        </div>
      </aside>
    </>
  )
}

function AnahtarFormu({ onKaydedildi, onKontrol }: { onKaydedildi: (d: AsistanDurumu) => void; onKontrol: () => void }) {
  const [anahtar, setAnahtar] = useState('')
  const [goster, setGoster] = useState(false)
  const [calisiyor, setCalisiyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)
  const temiz = anahtar.trim()
  const bicimHatali = temiz.length > 0 && !temiz.startsWith('sk-ant-')

  async function kaydet(e: FormEvent) {
    e.preventDefault()
    setCalisiyor(true)
    setHata(null)
    try {
      const d = await anahtarKaydet(temiz)
      setAnahtar('')
      onKaydedildi(d)
    } catch (err) {
      setHata(hataMetni(err))
    } finally {
      setCalisiyor(false)
    }
  }

  return (
    <div className="space-y-4">
      <div className="rounded-2xl bg-gradient-to-br from-violet-50 to-fuchsia-50 p-4 text-center">
        <p className="text-3xl">🔑</p>
        <h3 className="mt-1 font-black text-slate-800">Asistanı bağla</h3>
        <p className="mt-1 text-sm text-slate-600">
          Asistan Claude yapay zekasını kullanır. Bir kere API anahtarını girmen yeterli; sonra notlarını özetleyip soru üretebilirsin.
        </p>
      </div>

      <ol className="space-y-2 text-sm text-slate-700">
        <li className="flex gap-2">
          <span className="flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-violet-600 text-xs font-bold text-white">1</span>
          <span>
            <a href="https://console.anthropic.com/settings/keys" target="_blank" rel="noreferrer" className="baglanti">
              Anthropic Console ↗
            </a>{' '}
            sayfasında giriş yap ve <b>Create Key</b> ile bir anahtar oluştur.
          </span>
        </li>
        <li className="flex gap-2">
          <span className="flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-violet-600 text-xs font-bold text-white">2</span>
          <span>Anahtarı kopyalayıp aşağıya yapıştır.</span>
        </li>
      </ol>

      <form onSubmit={kaydet} className="space-y-2">
        <label className="block">
          <span className="etiket">Claude API anahtarı</span>
          <div className="relative">
            <input
              type={goster ? 'text' : 'password'}
              value={anahtar}
              onChange={(e) => setAnahtar(e.target.value)}
              placeholder="sk-ant-..."
              autoComplete="off"
              spellCheck={false}
              className="girdi pr-11 font-mono text-sm"
            />
            <button
              type="button"
              onClick={() => setGoster((g) => !g)}
              className="absolute right-2 top-1/2 mt-0.5 -translate-y-1/2 px-1"
              aria-label={goster ? 'Anahtarı gizle' : 'Anahtarı göster'}
            >
              {goster ? '🙈' : '👁️'}
            </button>
          </div>
        </label>
        {bicimHatali && <p className="text-xs text-rose-600">Claude API anahtarları &quot;sk-ant-&quot; ile başlar.</p>}
        {hata && <p className="uyari-hata">{hata}</p>}
        <button disabled={temiz.length < 20 || bicimHatali || calisiyor} className="buton-birincil w-full py-2.5">
          {calisiyor ? 'Anahtar doğrulanıyor...' : '🔗 Bağla ve başla'}
        </button>
      </form>

      <p className="text-xs leading-relaxed text-slate-500">
        🔒 Anahtar sadece bu bilgisayarda <code>appsettings.Local.json</code> dosyasına kaydedilir; GitHub'a gönderilmez. Kullanım ücreti
        Anthropic hesabından düşülür.
      </p>
      <button onClick={onKontrol} className="text-xs font-semibold text-violet-500 hover:underline">
        Anahtarı dosyaya elle ekledim, tekrar kontrol et
      </button>
    </div>
  )
}

function Dusunuyor({ metin }: { metin: string }) {
  const [saniye, setSaniye] = useState(0)
  useEffect(() => {
    const t = setInterval(() => setSaniye((s) => s + 1), 1000)
    return () => clearInterval(t)
  }, [])
  return (
    <div className="flex items-center gap-3 rounded-2xl bg-violet-50 p-4 text-sm font-semibold text-violet-700" role="status">
      <span className="h-5 w-5 shrink-0 animate-spin rounded-full border-[3px] border-violet-300 border-t-violet-700" />
      <span className="flex-1">
        {metin}
        <span className="block text-xs font-normal text-violet-500">
          {saniye} sn · genelde 10-60 sn sürer, paneli kapatabilirsin
        </span>
      </span>
    </div>
  )
}

const EN_FAZLA_NOT = 30

function OzetSekmesi({ kullaniciId, acilis, onSoruUret }: { kullaniciId: string; acilis: number; onSoruUret: (metin: string) => void }) {
  const [notlar, setNotlar] = useState<NotItem[] | null>(null)
  const [secili, setSecili] = useState<Set<string>>(new Set())
  const [uzunluk, setUzunluk] = useState<OzetUzunlugu>('orta')
  const [sonuc, setSonuc] = useState<OzetSonucu | null>(null)
  const [calisiyor, setCalisiyor] = useState(false)
  const [mesaj, setMesaj] = useState<Mesaj>(null)
  const [kaydedildi, setKaydedildi] = useState(false)

  const [sayac, setSayac] = useState(0)
  useVeriDegistiginde(() => setSayac((n) => n + 1))

  useEffect(() => {
    let aktif = true
    notlariListele(kullaniciId)
      .then((liste) => {
        if (!aktif) return
        setNotlar(liste)
        // Baska yerde silinen notlar secimden cikar
        setSecili((s) => new Set([...s].filter((id) => liste.some((n) => n.id === id))))
      })
      .catch((e) => aktif && setMesaj({ tur: 'hata', metin: hataMetni(e) }))
    return () => {
      aktif = false
    }
  }, [kullaniciId, acilis, sayac])

  const hepsi = notlar !== null && notlar.length > 0 && secili.size === notlar.length

  function sec(id: string) {
    setSecili((s) => {
      const y = new Set(s)
      if (y.has(id)) y.delete(id)
      else y.add(id)
      return y
    })
  }

  async function ozetle() {
    setCalisiyor(true)
    setMesaj(null)
    setSonuc(null)
    setKaydedildi(false)
    try {
      setSonuc(await notlariOzetle(kullaniciId, [...secili], uzunluk))
    } catch (e) {
      setMesaj({ tur: 'hata', metin: hataMetni(e) })
    } finally {
      setCalisiyor(false)
    }
  }

  const ozetMetni = (s: OzetSonucu) => [s.ozet, ...s.anahtarNoktalar.map((n) => `- ${n}`)].join('\n')

  async function notOlarakKaydet(s: OzetSonucu) {
    try {
      await notEkle({
        kullaniciId,
        baslik: `🤖 ${s.baslik}`.slice(0, 200),
        icerik: ozetMetni(s).slice(0, 5000),
        renk: 'mor',
        sabitlendi: false,
        klasorId: null,
        maddeler: [],
      })
      setKaydedildi(true)
      veriDegisti()
    } catch (e) {
      setMesaj({ tur: 'hata', metin: hataMetni(e) })
    }
  }

  if (notlar === null) return <p className="text-sm text-slate-500">Notlar yükleniyor...</p>
  if (notlar.length === 0)
    return (
      <p className="rounded-2xl border-2 border-dashed border-violet-200 p-6 text-center text-sm text-slate-500">
        Özetlenecek not yok.{' '}
        <Link to="/notlar" className="baglanti">
          Notlarım
        </Link>
        'dan not ekleyebilirsin.
      </p>
    )

  return (
    <div className="space-y-4">
      <div className="rounded-2xl border-2 border-violet-100">
        <label className="flex items-center gap-2 border-b border-violet-100 px-3 py-2 text-sm font-bold text-slate-700">
          <input
            type="checkbox"
            checked={hepsi}
            onChange={() => setSecili(hepsi ? new Set() : new Set(notlar.map((n) => n.id)))}
            className="h-4 w-4 accent-violet-600"
          />
          Özetlenecek notlar
          <span className="ml-auto text-xs font-semibold text-slate-400">{secili.size} seçili</span>
        </label>
        <ul className="max-h-56 overflow-y-auto">
          {notlar.map((n) => (
            <li key={n.id}>
              <label className="flex cursor-pointer items-start gap-2 px-3 py-2 text-sm hover:bg-violet-50">
                <input type="checkbox" checked={secili.has(n.id)} onChange={() => sec(n.id)} className="mt-0.5 h-4 w-4 accent-violet-600" />
                <span className="min-w-0 flex-1">
                  <span className="block truncate font-semibold text-slate-800">{n.baslik}</span>
                  <span className="block truncate text-xs text-slate-500">
                    {n.maddeler.length > 0 ? `☑️ ${n.maddeler.length} maddelik liste` : n.icerik}
                  </span>
                </span>
              </label>
            </li>
          ))}
        </ul>
      </div>

      <div className="flex items-center gap-2">
        <select value={uzunluk} onChange={(e) => setUzunluk(e.target.value as OzetUzunlugu)} className="girdi mt-0 w-auto py-2 text-sm" aria-label="Özet uzunluğu">
          <option value="kisa">Kısa özet</option>
          <option value="orta">Orta özet</option>
          <option value="uzun">Ayrıntılı özet</option>
        </select>
        <button onClick={ozetle} disabled={secili.size === 0 || secili.size > EN_FAZLA_NOT || calisiyor} className="buton-birincil flex-1 py-2">
          ✨ Özetle
        </button>
      </div>

      {secili.size > EN_FAZLA_NOT && (
        <p className="uyari-hata">Bir seferde en fazla {EN_FAZLA_NOT} not özetlenebilir ({secili.size} seçili).</p>
      )}
      {calisiyor && <Dusunuyor metin="Notların okunuyor ve özetleniyor..." />}
      {mesaj && <p className={mesaj.tur === 'basari' ? 'uyari-basari' : 'uyari-hata'}>{mesaj.metin}</p>}

      {sonuc && (
        <article className="space-y-3 rounded-2xl border-2 border-fuchsia-200 bg-gradient-to-br from-violet-50 to-fuchsia-50 p-4">
          <h3 className="font-black text-slate-800">{sonuc.baslik}</h3>
          <p className="whitespace-pre-wrap text-sm leading-relaxed text-slate-700">{sonuc.ozet}</p>
          {sonuc.anahtarNoktalar.length > 0 && (
            <div>
              <p className="mb-1 text-xs font-bold uppercase tracking-wide text-violet-500">Anahtar noktalar</p>
              <ul className="space-y-1 text-sm text-slate-700">
                {sonuc.anahtarNoktalar.map((n, i) => (
                  <li key={i} className="flex gap-2">
                    <span className="text-fuchsia-500">●</span>
                    {n}
                  </li>
                ))}
              </ul>
            </div>
          )}
          <div className="flex flex-wrap gap-2 pt-1">
            <button onClick={() => onSoruUret(ozetMetni(sonuc))} className="buton-birincil py-2 text-sm">
              ✨ Bu özetten soru üret
            </button>
            {kaydedildi ? (
              <Link to="/notlar" className="rounded-xl px-3 py-2 text-sm font-bold text-emerald-700">
                ✔ Not olarak kaydedildi →
              </Link>
            ) : (
              <button onClick={() => notOlarakKaydet(sonuc)} className="buton-hayalet py-2 text-sm">
                📝 Not olarak kaydet
              </button>
            )}
          </div>
        </article>
      )}
    </div>
  )
}

function SoruSekmesi({
  kullaniciId,
  acilis,
  metin,
  setMetin,
}: {
  kullaniciId: string
  acilis: number
  metin: string
  setMetin: (m: string) => void
}) {
  const [adet, setAdet] = useState(5)
  const [zorluk, setZorluk] = useState<Zorluk>('orta')
  const [secenekSayisi, setSecenekSayisi] = useState(4)
  const [sorular, setSorular] = useState<UretilenSoru[] | null>(null)
  const [secili, setSecili] = useState<Set<number>>(new Set())
  const [calisiyor, setCalisiyor] = useState(false)
  const [mesaj, setMesaj] = useState<Mesaj>(null)
  const [quizler, setQuizler] = useState<QuizItem[]>([])
  const [quizId, setQuizId] = useState('')
  const [klasorId, setKlasorId] = useState('')
  const [ekleniyor, setEkleniyor] = useState(false)
  const { klasorler, yenile: klasorleriYenile } = useKlasorler('Soru')
  const [sayac, setSayac] = useState(0)
  useVeriDegistiginde(() => setSayac((n) => n + 1))

  useEffect(() => {
    let aktif = true
    quizleriListele(kullaniciId)
      .then((liste) => {
        if (!aktif) return
        setQuizler(liste)
        // Secili quiz silindiyse secimi bosalt
        setQuizId((id) => (liste.some((q) => q.id === id) ? id : ''))
      })
      .catch(() => {})
    return () => {
      aktif = false
    }
  }, [kullaniciId, acilis, sayac])

  useEffect(() => {
    if (acilis > 0) klasorleriYenile()
  }, [acilis, klasorleriYenile])

  async function uret() {
    setCalisiyor(true)
    setMesaj(null)
    setSorular(null)
    try {
      const s = await soruUret(kullaniciId, metin, adet, zorluk, secenekSayisi)
      setSorular(s)
      setSecili(new Set(s.map((_, i) => i)))
    } catch (e) {
      setMesaj({ tur: 'hata', metin: hataMetni(e) })
    } finally {
      setCalisiyor(false)
    }
  }

  async function quizeEkle() {
    const quiz = quizler.find((q) => q.id === quizId)
    if (!quiz || !sorular) return
    setEkleniyor(true)
    setMesaj(null)
    // Eklenenler hata olsa bile listeden cikarilir; tekrar basinca ayni soru iki kez eklenmez
    const eklenenler = new Set<number>()
    let hata: unknown = null
    for (const i of [...secili].sort((a, b) => a - b)) {
      const s = sorular[i]
      try {
        await soruEkle(quiz.id, {
          metin: s.metin,
          sureSaniye: quiz.varsayilanSureSaniye,
          puan: 1000,
          klasorId: klasorId || null,
          secenekler: s.secenekler,
        })
        eklenenler.add(i)
      } catch (e) {
        hata = e
        break
      }
    }
    setSorular((liste) => liste?.filter((_, i) => !eklenenler.has(i)) ?? null)
    setSecili(new Set())
    if (eklenenler.size > 0) veriDegisti()
    setMesaj(
      hata
        ? { tur: 'hata', metin: `${eklenenler.size} soru eklendi, sonra hata oluştu: ${hataMetni(hata)}` }
        : { tur: 'basari', metin: `✔ ${eklenenler.size} soru "${quiz.baslik}" quizine eklendi.` },
    )
    setEkleniyor(false)
  }

  return (
    <div className="space-y-4">
      <label className="block">
        <span className="etiket">Kaynak metin</span>
        <textarea
          rows={6}
          value={metin}
          maxLength={20000}
          onChange={(e) => setMetin(e.target.value)}
          placeholder="Bir özet, ders notu veya paragraf yapıştır. İpucu: Özet sekmesinden 'Bu özetten soru üret' ile buraya otomatik gelir."
          className="girdi text-sm"
        />
        <span className="mt-1 block text-right text-xs text-slate-400">{metin.length} / 20.000</span>
      </label>

      <div className="grid grid-cols-3 gap-2 text-sm">
        <label>
          <span className="etiket text-xs">Soru sayısı</span>
          <select value={adet} onChange={(e) => setAdet(Number(e.target.value))} className="girdi py-2 text-sm">
            {[3, 5, 8, 10].map((n) => (
              <option key={n}>{n}</option>
            ))}
          </select>
        </label>
        <label>
          <span className="etiket text-xs">Zorluk</span>
          <select value={zorluk} onChange={(e) => setZorluk(e.target.value as Zorluk)} className="girdi py-2 text-sm">
            <option value="kolay">Kolay</option>
            <option value="orta">Orta</option>
            <option value="zor">Zor</option>
          </select>
        </label>
        <label>
          <span className="etiket text-xs">Seçenek</span>
          <select value={secenekSayisi} onChange={(e) => setSecenekSayisi(Number(e.target.value))} className="girdi py-2 text-sm">
            {[2, 3, 4].map((n) => (
              <option key={n}>{n}</option>
            ))}
          </select>
        </label>
      </div>

      <button onClick={uret} disabled={metin.trim().length < 20 || calisiyor || ekleniyor} className="buton-birincil w-full py-2.5">
        ✨ Soruları üret
      </button>

      {metin.trim().length > 0 && metin.trim().length < 20 && (
        <p className="text-xs text-slate-500">Soru üretmek için en az 20 karakterlik bir metin gerekiyor.</p>
      )}
      {calisiyor && <Dusunuyor metin="Sorular hazırlanıyor..." />}
      {ekleniyor && <Dusunuyor metin="Sorular quize ekleniyor..." />}
      {mesaj && <p className={mesaj.tur === 'basari' ? 'uyari-basari' : 'uyari-hata'}>{mesaj.metin}</p>}

      {sorular && sorular.length > 0 && (
        <div className="space-y-3">
          <label className="flex items-center gap-2 text-sm font-bold text-slate-700">
            <input
              type="checkbox"
              checked={secili.size === sorular.length}
              onChange={() => setSecili(secili.size === sorular.length ? new Set() : new Set(sorular.map((_, i) => i)))}
              className="h-4 w-4 accent-fuchsia-600"
            />
            Üretilen sorular
            <span className="ml-auto text-xs font-semibold text-slate-400">{secili.size} seçili</span>
          </label>
          <ul className="space-y-2">
            {sorular.map((s, i) => (
              <li key={i} className={`rounded-2xl border-2 p-3 ${secili.has(i) ? 'border-fuchsia-300 bg-fuchsia-50/50' : 'border-violet-100'}`}>
                <label className="flex cursor-pointer items-start gap-2">
                  <input
                    type="checkbox"
                    checked={secili.has(i)}
                    onChange={() =>
                      setSecili((x) => {
                        const y = new Set(x)
                        if (y.has(i)) y.delete(i)
                        else y.add(i)
                        return y
                      })
                    }
                    className="mt-0.5 h-4 w-4 accent-fuchsia-600"
                  />
                  <span className="text-sm font-bold text-slate-800">
                    {i + 1}. {s.metin}
                  </span>
                </label>
                <ul className="mt-2 space-y-1 pl-6">
                  {s.secenekler.map((x, j) => (
                    <li
                      key={j}
                      className={`flex items-center gap-2 rounded-lg px-2 py-1 text-xs ${
                        x.dogruMu ? 'bg-emerald-50 font-bold text-emerald-800' : 'text-slate-600'
                      }`}
                    >
                      <span className={`h-2 w-2 shrink-0 rounded-full ${SECENEK_RENKLERI[j % 4]}`} />
                      {x.metin}
                      {x.dogruMu && <span className="ml-auto">✔</span>}
                    </li>
                  ))}
                </ul>
                {s.aciklama && <p className="mt-2 pl-6 text-xs italic text-slate-500">💡 {s.aciklama}</p>}
              </li>
            ))}
          </ul>

          <div className="sticky bottom-0 space-y-2 rounded-2xl border-2 border-violet-200 bg-white p-3 shadow-lg">
            {quizler.length === 0 ? (
              <p className="text-sm text-slate-600">
                Soruları eklemek için önce{' '}
                <Link to="/quizler/yeni" className="baglanti">
                  bir quiz oluştur
                </Link>
                .
              </p>
            ) : (
              <>
                <div className="grid grid-cols-2 gap-2">
                  <select value={quizId} onChange={(e) => setQuizId(e.target.value)} className="girdi mt-0 py-2 text-sm" aria-label="Hedef quiz">
                    <option value="">📚 Quiz seç...</option>
                    {quizler.map((q) => (
                      <option key={q.id} value={q.id}>
                        {q.baslik}
                      </option>
                    ))}
                  </select>
                  <select value={klasorId} onChange={(e) => setKlasorId(e.target.value)} className="girdi mt-0 py-2 text-sm" aria-label="Klasör">
                    <option value="">📄 Klasörsüz</option>
                    {klasorler.map((k) => (
                      <option key={k.id} value={k.id}>
                        📁 {k.ad}
                      </option>
                    ))}
                  </select>
                </div>
                <button onClick={quizeEkle} disabled={!quizId || secili.size === 0 || ekleniyor} className="buton-birincil w-full py-2 text-sm">
                  + Seçilen {secili.size} soruyu quize ekle
                </button>
              </>
            )}
          </div>
        </div>
      )}
    </div>
  )
}
