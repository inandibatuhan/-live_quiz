import { useRef, type ClipboardEvent, type KeyboardEvent } from 'react'

interface Props {
  deger: string
  onChange: (deger: string) => void
  uzunluk?: number
  hatali?: boolean
}

/**
 * 6 ayri kutucuktan olusan kod girisi. Yazdikca sonraki kutuya gecer,
 * Backspace ile geri gelir, e-postadan kopyalanan kod yapistirilinca tum kutular dolar.
 */
export default function KodKutulari({ deger, onChange, uzunluk = 6, hatali }: Props) {
  const kutular = useRef<(HTMLInputElement | null)[]>([])
  const haneler = Array.from({ length: uzunluk }, (_, i) => deger[i] ?? '')

  function odakla(i: number) {
    kutular.current[Math.max(0, Math.min(uzunluk - 1, i))]?.focus()
  }

  function yaz(i: number, girilen: string) {
    const rakamlar = girilen.replace(/\D/g, '')
    if (!rakamlar) return
    // Birden fazla rakam gelirse (otomatik doldurma) bu kutudan itibaren dagit
    const yeni = haneler.slice()
    rakamlar.split('').forEach((r, k) => {
      if (i + k < uzunluk) yeni[i + k] = r
    })
    onChange(yeni.join('').slice(0, uzunluk))
    odakla(i + rakamlar.length)
  }

  function tus(i: number, e: KeyboardEvent<HTMLInputElement>) {
    if (e.key === 'Backspace') {
      e.preventDefault()
      const yeni = haneler.slice()
      if (yeni[i]) {
        yeni[i] = ''
      } else if (i > 0) {
        yeni[i - 1] = ''
        odakla(i - 1)
      }
      onChange(yeni.join(''))
    } else if (e.key === 'ArrowLeft') odakla(i - 1)
    else if (e.key === 'ArrowRight') odakla(i + 1)
  }

  function yapistir(e: ClipboardEvent<HTMLInputElement>) {
    const rakamlar = e.clipboardData.getData('text').replace(/\D/g, '').slice(0, uzunluk)
    if (!rakamlar) return
    e.preventDefault()
    onChange(rakamlar)
    odakla(rakamlar.length)
  }

  return (
    <div className="flex justify-center gap-2" role="group" aria-label="6 haneli kod">
      {haneler.map((h, i) => (
        <input
          key={i}
          ref={(el) => {
            kutular.current[i] = el
          }}
          value={h}
          inputMode="numeric"
          autoComplete={i === 0 ? 'one-time-code' : 'off'}
          maxLength={uzunluk}
          aria-label={`${i + 1}. hane`}
          onChange={(e) => yaz(i, e.target.value)}
          onKeyDown={(e) => tus(i, e)}
          onPaste={yapistir}
          onFocus={(e) => e.target.select()}
          className={`h-14 w-11 rounded-xl border-2 text-center text-2xl font-black transition focus:outline-none focus:ring-4 sm:w-12 ${
            hatali
              ? 'border-rose-300 bg-rose-50 text-rose-700 focus:ring-rose-100'
              : h
                ? 'border-violet-400 bg-violet-50 text-violet-700 focus:ring-fuchsia-100'
                : 'border-violet-100 bg-white text-slate-800 focus:border-fuchsia-400 focus:ring-fuchsia-100'
          }`}
        />
      ))}
    </div>
  )
}
