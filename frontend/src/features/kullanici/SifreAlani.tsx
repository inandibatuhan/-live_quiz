import { useState } from 'react'

interface Props {
  etiket: string
  deger: string
  onChange: (deger: string) => void
  autoComplete: 'current-password' | 'new-password'
  minLength?: number
}

/** Sifre input'u + goster/gizle dugmesi. Giris ve Kayit sayfalari ortak kullanir. */
export default function SifreAlani({ etiket, deger, onChange, autoComplete, minLength }: Props) {
  const [gorunur, setGorunur] = useState(false)

  return (
    <label className="block">
      <span className="etiket">{etiket}</span>
      <div className="relative">
        <input
          type={gorunur ? 'text' : 'password'}
          required
          minLength={minLength}
          autoComplete={autoComplete}
          value={deger}
          onChange={(e) => onChange(e.target.value)}
          className="girdi pr-12"
        />
        <button
          type="button"
          onClick={() => setGorunur(!gorunur)}
          aria-label={gorunur ? 'Şifreyi gizle' : 'Şifreyi göster'}
          className="absolute right-2 top-1/2 mt-0.5 -translate-y-1/2 rounded-lg px-2 py-1 text-lg hover:bg-violet-50"
        >
          {gorunur ? '🙈' : '👁️'}
        </button>
      </div>
    </label>
  )
}
