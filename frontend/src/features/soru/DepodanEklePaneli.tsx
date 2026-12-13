import { useEffect, useState } from 'react'
import { oturumuGetir } from '../kullanici/oturum'
import { soruDeposu, soruKopyala } from './soruApi'
import type { SoruDeposuItem } from './tipler'

interface Props {
  quizId: string
  onEklendi: () => void
  onKapat: () => void
}

/** Quiz detayinda: diger quizlerdeki sorulari arayip bu quize kopyalama paneli. */
export default function DepodanEklePaneli({ quizId, onEklendi, onKapat }: Props) {
  const [ara, setAra] = useState('')
  const [liste, setListe] = useState<SoruDeposuItem[] | null>(null)
  const [eklenenler, setEklenenler] = useState<string[]>([])
  const [hata, setHata] = useState<string | null>(null)

  useEffect(() => {
    const kullanici = oturumuGetir()
    if (!kullanici) return
    let aktif = true
    // Yazarken her tusa basista istek atmamak icin kisa gecikme
    const t = setTimeout(() => {
      soruDeposu(kullanici.kullaniciId, ara)
        .then((veri) => aktif && setListe(veri.filter((k) => k.quizId !== quizId)))
        .catch((err) => aktif && setHata(err instanceof Error ? err.message : 'Depo yüklenemedi.'))
    }, 250)
    return () => {
      aktif = false
      clearTimeout(t)
    }
  }, [ara, quizId])

  async function ekle(soruId: string) {
    try {
      await soruKopyala(quizId, soruId)
      setEklenenler((e) => [...e, soruId])
      onEklendi()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Soru eklenemedi.')
    }
  }

  return (
    <div className="kart p-5 space-y-3 ring-4 ring-sky-100">
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-bold text-slate-800">📦 Soru Deposundan Ekle</h2>
        <button onClick={onKapat} className="buton-hayalet px-3 py-1 text-sm">
          Kapat ✕
        </button>
      </div>
      <input value={ara} onChange={(e) => setAra(e.target.value)} placeholder="🔎 Soru veya quiz ara..." className="girdi" />
      {hata && <p className="uyari-hata">{hata}</p>}
      {liste === null && <p className="text-sm text-slate-500">Yükleniyor...</p>}
      {liste?.length === 0 && <p className="text-sm text-slate-500">Diğer quizlerinde eşleşen soru yok.</p>}
      <ul className="max-h-80 space-y-2 overflow-y-auto pr-1">
        {liste?.map(({ soru, quizBaslik }) => {
          const eklendi = eklenenler.includes(soru.id)
          return (
            <li key={soru.id} className="flex items-center gap-3 rounded-xl border border-violet-100 bg-white p-3">
              <div className="min-w-0 flex-1">
                <p className="truncate font-semibold text-slate-800">{soru.metin}</p>
                <p className="text-xs text-slate-500">
                  {quizBaslik} · {soru.secenekler.length} seçenek · {soru.puan} puan
                </p>
              </div>
              <button disabled={eklendi} onClick={() => ekle(soru.id)} className="buton-vurgu px-3 py-1.5 text-sm">
                {eklendi ? '✔ Eklendi' : '+ Ekle'}
              </button>
            </li>
          )
        })}
      </ul>
    </div>
  )
}
