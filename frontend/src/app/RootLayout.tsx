import { Outlet } from 'react-router-dom'
import AsistanPaneli from '../features/asistan/AsistanPaneli'
import Navbar from '../shared/ui/Navbar'

export default function RootLayout() {
  // Arka plan rengi index.css'teki body temasindan gelir
  return (
    <div className="min-h-screen flex flex-col">
      <Navbar />
      <main className="flex-1">
        <Outlet />
      </main>
      {/* Sag kenarda yapay zeka asistani (sadece giris yapmis kullanicilara) */}
      <AsistanPaneli />
    </div>
  )
}
