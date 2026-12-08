import { Link, useLocation } from 'react-router-dom'

export default function Navbar() {
  const location = useLocation()

  const linkler = [
    { baslik: 'Kayıt Ol', yol: '/kayit' },
    { baslik: 'Örnek CRUD Tablosu', yol: '/ornek-tablo' },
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
        </nav>
      </div>
    </header>
  )
}
