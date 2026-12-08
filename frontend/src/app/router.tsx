import { createBrowserRouter, Navigate } from 'react-router-dom'
import RootLayout from './RootLayout'
import KayitSayfasi from '../features/kullanici/KayitSayfasi'
import GirisSayfasi from '../features/kullanici/GirisSayfasi'
import OrnekTabloSayfasi from '../features/ornekTablo/OrnekTabloSayfasi'

/**
 * Tüm sayfa yönlendirmeleri burada tanımlanır.
 * Yeni sayfa eklerken:
 * 1. features/<ozellik>/ altına sayfanızı yazın.
 * 2. Aşağıdaki children listesine sadece bir satır ekleyin.
 */
export const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      { index: true, element: <Navigate to="/giris" replace /> },
      //{ index: true, element: <Navigate to="/ornek-tablo" replace /> },
      { path: 'giris', element: <GirisSayfasi /> },
      { path: 'kayit', element: <KayitSayfasi /> },
      { path: 'ornek-tablo', element: <OrnekTabloSayfasi /> },
      // { path: 'quizler', element: <QuizSayfasi /> }, // Örnek yeni sayfa
    ],
  },
])
