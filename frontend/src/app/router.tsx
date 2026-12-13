import { createBrowserRouter, Navigate } from 'react-router-dom'
import RootLayout from './RootLayout'
import KayitSayfasi from '../features/kullanici/KayitSayfasi'
import GirisSayfasi from '../features/kullanici/GirisSayfasi'
import OrnekTabloSayfasi from '../features/ornekTablo/OrnekTabloSayfasi'
import KorumaliSayfa from '../shared/KorumaliSayfa'
import MisafirSayfa from '../shared/MisafirSayfa'
import QuizListeSayfasi from '../features/quiz/QuizListeSayfasi'
import QuizOlusturSayfasi from '../features/quiz/QuizOlusturSayfasi'
import QuizDetaySayfasi from '../features/quiz/QuizDetaySayfasi'

/**
 * Tüm sayfa yönlendirmeleri burada tanımlanır.
 * Yeni sayfa eklerken:
 * 1. features/<ozellik>/ altına sayfanızı yazın.
 * 2. Aşağıdaki children listesine sadece bir satır ekleyin.
 *    Giriş gerektiren sayfaları KorumaliSayfa'nın children listesine ekleyin.
 */
export const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      // Giriş yapılmamışsa KorumaliSayfa /giris'e yönlendirir
      { index: true, element: <Navigate to="/quizler" replace /> },
      {
        // Giris yapmis kullanici bu sayfalara gelirse Quizlerim'e yonlendirilir
        element: <MisafirSayfa />,
        children: [
          { path: 'giris', element: <GirisSayfasi /> },
          { path: 'kayit', element: <KayitSayfasi /> },
        ],
      },
      { path: 'ornek-tablo', element: <OrnekTabloSayfasi /> },
      {
        element: <KorumaliSayfa />,
        children: [
          { path: 'quizler', element: <QuizListeSayfasi /> },
          { path: 'quizler/yeni', element: <QuizOlusturSayfasi /> },
          { path: 'quizler/:quizId', element: <QuizDetaySayfasi /> },
        ],
      },
    ],
  },
])
