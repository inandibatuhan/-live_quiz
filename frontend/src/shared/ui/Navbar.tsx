import { Link, NavLink, useLocation, useNavigate } from 'react-router-dom'
import { oturumuGetir, oturumuKapat } from '../../features/kullanici/oturum'

/** Giris yapan kullanicinin menusu (soldan saga bu sirayla gorunur) */
const UYE_LINKLERI = [
  { baslik: '📚 Quizlerim', yol: '/quizler' },
  { baslik: '🧪 Örnek CRUD', yol: '/ornek-tablo' },
]

function basHarfler(adSoyad: string) {
  return adSoyad
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((k) => k[0].toLocaleUpperCase('tr-TR'))
    .join('')
}

export default function Navbar() {
  const navigate = useNavigate()
  // useLocation sayesinde her sayfa degisiminde Navbar yeniden cizilir;
  // boylece giris/cikis sonrasi localStorage'daki guncel bilgi okunur
  useLocation()
  const kullanici = oturumuGetir()

  function cikisYap() {
    oturumuKapat()
    navigate('/giris', { replace: true, state: { mesaj: 'Çıkış yaptın. Görüşmek üzere! 👋' } })
  }

  return (
    <header className="sticky top-0 z-50 border-b border-violet-100 bg-white/80 backdrop-blur">
      <div className="mx-auto flex h-16 max-w-5xl items-center justify-between gap-3 px-4 sm:px-6">
        <Link to="/" className="flex items-center gap-2">
          <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-gradient-to-br from-violet-600 via-fuchsia-500 to-amber-400 text-lg shadow-md">
            ⚡
          </span>
          <span className="text-xl font-black bg-gradient-to-r from-violet-700 to-fuchsia-500 bg-clip-text text-transparent">
            Live Quiz
          </span>
        </Link>

        {kullanici ? (
          <div className="flex items-center gap-1 sm:gap-2">
            <nav className="flex items-center gap-1">
              {UYE_LINKLERI.map(({ baslik, yol }) => (
                <NavLink
                  key={yol}
                  to={yol}
                  // /quizler/123 gibi alt sayfalarda da Quizlerim aktif gorunur
                  className={({ isActive }) =>
                    `rounded-xl px-3 py-2 text-sm font-bold transition ${
                      isActive
                        ? 'bg-gradient-to-r from-violet-600 to-fuchsia-500 text-white shadow'
                        : 'text-slate-600 hover:bg-violet-100 hover:text-violet-700'
                    }`
                  }
                >
                  {baslik}
                </NavLink>
              ))}
            </nav>

            <div className="ml-1 flex items-center gap-2 border-l border-violet-100 pl-2 sm:pl-3">
              <span
                title={kullanici.adSoyad}
                className="flex h-9 w-9 items-center justify-center rounded-full bg-gradient-to-br from-amber-300 to-orange-400 text-sm font-black text-amber-950"
              >
                {basHarfler(kullanici.adSoyad)}
              </span>
              <span className="hidden text-sm text-slate-600 md:inline">
                Hoş geldin, <strong className="text-slate-800">{kullanici.adSoyad}</strong>
              </span>
              <button
                onClick={cikisYap}
                className="rounded-xl px-3 py-2 text-sm font-bold text-rose-600 transition hover:bg-rose-50"
              >
                Çıkış Yap
              </button>
            </div>
          </div>
        ) : (
          <nav className="flex items-center gap-2">
            <NavLink to="/giris" className="buton-hayalet px-4 py-2 text-sm">
              Giriş Yap
            </NavLink>
            <NavLink to="/kayit" className="buton-vurgu px-4 py-2 text-sm">
              Kayıt Ol
            </NavLink>
          </nav>
        )}
      </div>
    </header>
  )
}
