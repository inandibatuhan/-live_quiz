import { Link, NavLink, useLocation, useNavigate } from 'react-router-dom'
import { oturumuGetir, oturumuKapat } from '../../features/kullanici/oturum'

/** Giris yapan kullanicinin menusu (soldan saga bu sirayla gorunur) */
const UYE_LINKLERI = [
  { ikon: '📚', baslik: 'Quizlerim', yol: '/quizler' },
  { ikon: '📦', baslik: 'Soru Deposu', yol: '/soru-deposu' },
  { ikon: '📝', baslik: 'Notlarım', yol: '/notlar' },
  { ikon: '🎮', baslik: 'Quize Katıl', yol: '/katil' },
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
      <div className="mx-auto flex h-16 max-w-7xl items-center justify-between gap-3 px-4 sm:px-6">
        <Link to="/" className="flex shrink-0 items-center gap-2">
          <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-gradient-to-br from-violet-600 via-fuchsia-500 to-amber-400 text-lg shadow-md">
            ⚡
          </span>
          <span className="hidden whitespace-nowrap text-xl font-black sm:inline bg-gradient-to-r from-violet-700 to-fuchsia-500 bg-clip-text text-transparent">
            Live Quiz
          </span>
        </Link>

        {kullanici ? (
          <div className="flex items-center gap-1 sm:gap-2">
            <nav className="flex items-center gap-1">
              {UYE_LINKLERI.map(({ ikon, baslik, yol }) => (
                <NavLink
                  key={yol}
                  to={yol}
                  title={baslik}
                  // /quizler/123 gibi alt sayfalarda da Quizlerim aktif gorunur
                  className={({ isActive }) =>
                    `rounded-xl px-2.5 py-2 text-sm font-bold transition lg:px-3 ${
                      isActive
                        ? 'bg-gradient-to-r from-violet-600 to-fuchsia-500 text-white shadow'
                        : 'text-slate-600 hover:bg-violet-100 hover:text-violet-700'
                    }`
                  }
                >
                  {ikon}
                  <span className="ml-1 hidden lg:inline">{baslik}</span>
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
              <span className="hidden max-w-48 truncate text-sm text-slate-600 md:inline">
                Hoş geldin, <strong className="text-slate-800">{kullanici.adSoyad}</strong>
              </span>
              <button
                onClick={cikisYap}
                className="whitespace-nowrap rounded-xl px-2 py-2 text-sm font-bold text-rose-600 transition hover:bg-rose-50 sm:px-3"
              >
                Çıkış Yap
              </button>
            </div>
          </div>
        ) : (
          <nav className="flex items-center gap-2">
            <NavLink to="/katil" className="buton-hayalet px-3 py-2 text-sm">
              🎮 <span className="hidden sm:inline">Quize Katıl</span>
            </NavLink>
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
