import { Outlet } from 'react-router-dom'
import Navbar from '../shared/ui/Navbar'

export default function RootLayout() {
  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 flex flex-col">
      <Navbar />
      <main className="flex-1">
        <Outlet />
      </main>
    </div>
  )
}
