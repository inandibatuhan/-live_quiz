import type { SiralamaSatiri } from './tipler'

/** Dairesel geri sayim gostergesi */
export function Sayac({ kalanMs, toplamSaniye }: { kalanMs: number; toplamSaniye: number }) {
  const saniye = Math.ceil(kalanMs / 1000)
  const oran = toplamSaniye > 0 ? kalanMs / (toplamSaniye * 1000) : 0
  const renk = saniye <= 5 ? 'text-rose-500' : 'text-violet-600'
  return (
    <div className="relative h-20 w-20 shrink-0">
      <svg viewBox="0 0 36 36" className="h-20 w-20 -rotate-90">
        <circle cx="18" cy="18" r="16" fill="white" stroke="#ede9fe" strokeWidth="3.5" />
        <circle
          cx="18"
          cy="18"
          r="16"
          fill="none"
          stroke="currentColor"
          strokeWidth="3.5"
          strokeLinecap="round"
          strokeDasharray={`${oran * 100.5} 100.5`}
          className={`${renk} transition-all duration-200`}
        />
      </svg>
      <span className={`absolute inset-0 flex items-center justify-center text-2xl font-black ${renk}`}>{saniye}</span>
    </div>
  )
}

const MADALYA = ['🥇', '🥈', '🥉']

export function SiralamaListesi({ siralama, vurgula }: { siralama: SiralamaSatiri[]; vurgula?: string }) {
  if (siralama.length === 0) return <p className="text-center text-slate-500">Henüz katılımcı yok.</p>
  return (
    <ol className="space-y-2">
      {siralama.map((s) => (
        <li
          key={s.katilimciId}
          className={`flex items-center gap-3 rounded-2xl px-4 py-2.5 font-bold ${
            s.katilimciId === vurgula
              ? 'bg-gradient-to-r from-amber-300 to-orange-400 text-amber-950 shadow'
              : 'bg-white/90 text-slate-700 border border-violet-100'
          }`}
        >
          <span className="w-8 text-center text-lg">{MADALYA[s.sira - 1] ?? `${s.sira}.`}</span>
          <span className="flex-1 truncate">{s.takmaAd}</span>
          <span className="tabular-nums">{s.puan.toLocaleString('tr-TR')}</span>
        </li>
      ))}
    </ol>
  )
}

/** Oyun sonu: ilk 3 kursu */
export function Podyum({ siralama }: { siralama: SiralamaSatiri[] }) {
  const [birinci, ikinci, ucuncu] = siralama
  const sutun = (s: SiralamaSatiri | undefined, yukseklik: string, renk: string) => (
    <div className="flex w-1/3 flex-col items-center justify-end">
      {s && (
        <>
          {/* Esit puanda ayni madalya (ornegin iki tane 🥈) */}
          <span className="text-4xl">{MADALYA[s.sira - 1] ?? `${s.sira}.`}</span>
          <span className="mt-1 max-w-full truncate px-1 font-black text-slate-800">{s.takmaAd}</span>
          <span className="text-sm font-bold text-slate-500">{s.puan.toLocaleString('tr-TR')} puan</span>
        </>
      )}
      <div className={`mt-2 w-full rounded-t-2xl ${renk} ${yukseklik}`} />
    </div>
  )
  return (
    <div className="flex items-end gap-2">
      {sutun(ikinci, 'h-24', 'bg-gradient-to-t from-slate-300 to-slate-200')}
      {sutun(birinci, 'h-36', 'bg-gradient-to-t from-amber-400 to-yellow-300')}
      {sutun(ucuncu, 'h-16', 'bg-gradient-to-t from-orange-400 to-orange-300')}
    </div>
  )
}
