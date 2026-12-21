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
import SifremiUnuttumSayfasi from '../features/kullanici/SifremiUnuttumSayfasi'
import SoruDeposuSayfasi from '../features/soru/SoruDeposuSayfasi'
import NotlarSayfasi from '../features/not/NotlarSayfasi'
import KatilSayfasi from '../features/oturum/KatilSayfasi'
import LobiSayfasi from '../features/oturum/LobiSayfasi'
import HostOyunSayfasi from '../features/oyun/HostOyunSayfasi'
import OyuncuOyunSayfasi from '../features/oyun/OyuncuOyunSayfasi'
import SonucSayfasi from '../features/oyun/SonucSayfasi'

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
          { path: 'sifremi-unuttum', element: <SifremiUnuttumSayfasi /> },
          // Eski baglanti tabanli adres: artik kod ile sifirlaniyor
          { path: 'sifre-yenile', element: <Navigate to="/sifremi-unuttum" replace /> },
        ],
      },
      { path: 'ornek-tablo', element: <OrnekTabloSayfasi /> },
      // Canli oyuna katilim herkese acik (uyelik gerekmez)
      { path: 'katil', element: <KatilSayfasi /> },
      { path: 'oyun/:oturumId', element: <OyuncuOyunSayfasi /> },
      { path: 'oturumlar/:oturumId/sonuc', element: <SonucSayfasi /> },
      // Eski adres
      { path: 'oyna', element: <Navigate to="/katil" replace /> },
      {
        element: <KorumaliSayfa />,
        children: [
          { path: 'quizler', element: <QuizListeSayfasi /> },
          { path: 'quizler/yeni', element: <QuizOlusturSayfasi /> },
          { path: 'quizler/:quizId', element: <QuizDetaySayfasi /> },
          { path: 'soru-deposu', element: <SoruDeposuSayfasi /> },
          { path: 'notlar', element: <NotlarSayfasi /> },
          { path: 'oturumlar/:oturumId/lobi', element: <LobiSayfasi /> },
          { path: 'oturumlar/:oturumId/oyun', element: <HostOyunSayfasi /> },
        ],
      },
    ],
  },
])
