import type { FormEvent, ReactNode } from 'react'

interface Props {
  emoji: string
  baslik: string
  altBaslik: string
  onSubmit: (e: FormEvent) => void
  children: ReactNode
  /** Kartin altindaki "Hesabiniz yok mu? ..." satiri */
  altBilgi: ReactNode
}

/** Giris ve Kayit sayfalarinin ortak cercevesi (ayni gorunum, tekrar eden kod yok). */
export default function AuthKart({ emoji, baslik, altBaslik, onSubmit, children, altBilgi }: Props) {
  return (
    <div className="min-h-[calc(100vh-65px)] flex items-center justify-center p-4">
      <div className="w-full max-w-md">
        <div className="text-center mb-6">
          <div className="mx-auto mb-3 flex h-16 w-16 items-center justify-center rounded-2xl bg-gradient-to-br from-violet-500 via-fuchsia-500 to-amber-400 text-3xl shadow-lg shadow-fuchsia-300/50">
            {emoji}
          </div>
          <h1 className="text-3xl font-black text-slate-800">{baslik}</h1>
          <p className="mt-1 text-slate-500">{altBaslik}</p>
        </div>

        <form onSubmit={onSubmit} className="kart p-7 space-y-4">
          {children}
        </form>

        <p className="mt-5 text-center text-sm text-slate-600">{altBilgi}</p>
      </div>
    </div>
  )
}
