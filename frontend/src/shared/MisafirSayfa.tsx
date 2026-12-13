import { Navigate, Outlet } from 'react-router-dom'
import { oturumuGetir } from '../features/kullanici/oturum'

/**
 * Sadece giris YAPMAMIS kullanicilarin gorecegi sayfalari sarmalar (Giris, Kayit).
 * Zaten giris yapmis biri bu sayfalara gelirse dogrudan Quizlerim'e gider.
 */
export default function MisafirSayfa() {
  if (oturumuGetir()) return <Navigate to="/quizler" replace />
  return <Outlet />
}
