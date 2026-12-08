import { Link, useLocation, useNavigate } from 'react-router-dom'
import { oturumuGetir, oturumuKapat } from '../../features/kullanici/oturum'

export default function Navbar() {
  const location = useLocation()
  const navigate = useNavigate()

  // Her sayfa degisiminde Navbar yeniden cizilir, bu yuzden localStorage'dan guncel bilgi okunur
  const kullanici = oturumuGetir()

  function cikisYap() {
    oturumuKapat()
    navigate('/giris')
  }

  const linkler = kullanici
    ? [
        { baslik: 'Quizlerim', yol: '/quizler' },
        { baslik: 'Örnek CRUD Tablosu', yol: '/ornek-tablo' },
      ]
    : [
        { baslik: 'Giriş Yap', yol: '/giris' },
        { baslik: 'Kayıt Ol', yol: '/kayit' },
      ]

  return (
    <header className="bg-white border-b border-slate-200 sticky top-0 z-50">
      <div className="max-w-5xl mx-auto px-6 h-16 flex items-center justify-between">
        <Link to="/" className="flex items-center space-x-2">
          <span className="text-xl font-black bg-gradient-to-r from-indigo-600 to-violet-600 bg-clip-text text-transparent">
            Live Quiz
          </span>
          <span className="text-xs font-semibold px-2 py-0.5 rounded-full bg-indigo-50 text-indigo-700">
            v1.0
          </span>
        </Link>

        <nav className="flex items-center space-x-1">
          {linkler.map(({ baslik, yol }) => {
            const aktif = location.pathname === yol
            return (
              <Link
                key={yol}
                to={yol}
                className={`px-3 py-1.5 rounded-lg text-sm font-semibold transition-colors ${
                  aktif
                    ? 'bg-indigo-600 text-white'
                    : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                }`}
              >
                {baslik}
              </Link>
            )
          })}

          {kullanici && (
            <>
              <span className="px-3 text-sm text-slate-700">
                Hoş geldin, <strong>{kullanici.adSoyad}</strong>
              </span>
              <button
                onClick={cikisYap}
                className="px-3 py-1.5 rounded-lg text-sm font-semibold text-rose-600 hover:bg-rose-50"
              >
                Çıkış Yap
              </button>
            </>
          )}
        </nav>
      </div>
    </header>
  )
}
