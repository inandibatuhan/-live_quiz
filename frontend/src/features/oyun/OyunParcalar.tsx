import { MADALYA, SECENEK_STILLERI, type OyunSecenek, type SiralamaItem } from './tipler'

/** Dairesel geri sayim gostergesi */
export function Sayac({ kalanMs, toplamSaniye }: { kalanMs: number; toplamSaniye: number }) {
  const saniye = Math.ceil(kalanMs / 1000)
  const oran = toplamSaniye > 0 ? kalanMs / (toplamSaniye * 1000) : 0
  const renk = saniye <= 5 ? 'text-rose-500' : 'text-violet-600'
  return (
    <div className="relative h-20 w-20 shrink-0" aria-label={`Kalan süre ${saniye} saniye`}>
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

/** Renkli sik kutusu. onSec verilirse tiklanabilir buton olur, verilmezse sadece gosterir (Host). */
export function SecenekKutusu({
  secenek,
  sira,
  onSec,
  kilitli = false,
  secildi = false,
}: {
  secenek: OyunSecenek
  sira: number
  onSec?: () => void
  kilitli?: boolean
  secildi?: boolean
}) {
  const stil = SECENEK_STILLERI[sira % 4]
  const sinif = `flex min-h-24 items-center gap-3 rounded-2xl p-4 text-left text-lg font-bold text-white shadow-lg transition ${stil.renk} ${
    kilitli && !secildi ? 'opacity-40' : ''
  } ${secildi ? 'ring-4 ring-violet-900/60' : ''}`

  const icerik = (
    <>
      <span className="text-2xl">{stil.sekil}</span>
      <span className="flex-1">{secenek.metin}</span>
      {secildi && <span className="text-2xl">✓</span>}
    </>
  )

  if (!onSec) return <div className={sinif}>{icerik}</div>
  return (
    <button disabled={kilitli} onClick={onSec} className={`${sinif} enabled:hover:brightness-110 enabled:active:scale-95`}>
      {icerik}
    </button>
  )
}

/** Oyun sonu: ilk 3 kursu */
export function Podyum({ siralama }: { siralama: SiralamaItem[] }) {
  const [birinci, ikinci, ucuncu] = siralama
  const sutun = (s: SiralamaItem | undefined, yukseklik: string, renk: string) => (
    <div className="flex w-1/3 flex-col items-center justify-end">
      {s && (
        <>
          <span className="text-4xl">{MADALYA[s.sira - 1]}</span>
          <span className="mt-1 max-w-full truncate px-1 font-black text-slate-800">{s.takmaAd}</span>
          <span className="text-sm font-bold text-slate-500">{s.toplamPuan.toLocaleString('tr-TR')} puan</span>
        </>
      )}
      <div className={`mt-2 w-full rounded-t-2xl ${renk} ${yukseklik}`} />
    </div>
  )
  return (
    <div className="flex items-end gap-2">
      {sutun(ikinci, 'h-24', 'bg-linear-to-t from-slate-300 to-slate-200')}
      {sutun(birinci, 'h-36', 'bg-linear-to-t from-amber-400 to-yellow-300')}
      {sutun(ucuncu, 'h-16', 'bg-linear-to-t from-orange-400 to-orange-300')}
    </div>
  )
}
