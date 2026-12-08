import { Navigate, Outlet } from 'react-router-dom'
import { oturumuGetir } from '../features/kullanici/oturum'

/**
 * Giris gerektiren sayfalari sarmalar. Giris yoksa /giris'e yonlendirir.
 * router.tsx'te: { element: <KorumaliSayfa />, children: [ ...korunan sayfalar ] }
 */
export default function KorumaliSayfa() {
  if (!oturumuGetir()) {
    return (
      <Navigate to="/giris" replace state={{ mesaj: 'Bu sayfayı görmek için giriş yapmalısınız.' }} />
    )
  }

  return <Outlet />
}
