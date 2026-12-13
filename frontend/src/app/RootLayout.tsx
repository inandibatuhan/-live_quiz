import { Outlet } from 'react-router-dom'
import Navbar from '../shared/ui/Navbar'

export default function RootLayout() {
  // Arka plan rengi index.css'teki body temasindan gelir
  return (
    <div className="min-h-screen flex flex-col">
      <Navbar />
      <main className="flex-1">
        <Outlet />
      </main>
    </div>
  )
}
