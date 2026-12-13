import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import AuthKart from './AuthKart'
import SifreAlani from './SifreAlani'
import { girisYap } from './kullaniciApi'
import { oturumuKaydet } from './oturum'

/** Kayit/cikis/korumali sayfadan gelirken tasinan bilgi */
interface GelenDurum {
  mesaj?: string
  email?: string
}

export default function GirisSayfasi() {
  const navigate = useNavigate()
  const gelen = (useLocation().state ?? {}) as GelenDurum

  // Kayittan geldiyse e-posta hazir dolu gelir, kullanici sadece sifresini yazar
  const [email, setEmail] = useState(gelen.email ?? '')
  const [sifre, setSifre] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      const sonuc = await girisYap({ email, sifre })
      oturumuKaydet({ kullaniciId: sonuc.kullaniciId!, adSoyad: sonuc.adSoyad! })
      navigate('/quizler', { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Giris sirasinda hata olustu')
      setSifre('')
      setYukleniyor(false)
    }
  }

  return (
    <AuthKart
      emoji="🎯"
      baslik="Tekrar hoş geldin!"
      altBaslik="Quizlerine devam etmek için giriş yap"
      onSubmit={gonder}
      altBilgi={
        <>
          Hesabın yok mu?{' '}
          <Link to="/kayit" className="baglanti">
            Hemen kayıt ol
          </Link>
        </>
      }
    >
      {gelen.mesaj && !hata && (
        <p role="status" className="uyari-basari">
          {gelen.mesaj}
        </p>
      )}

      <label className="block">
        <span className="etiket">E-posta</span>
        <input
          type="email"
          required
          autoFocus={!gelen.email}
          autoComplete="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          placeholder="ornek@okul.edu.tr"
          className="girdi"
        />
      </label>

      <div>
        <SifreAlani etiket="Şifre" deger={sifre} onChange={setSifre} autoComplete="current-password" />
        <div className="mt-1.5 text-right">
          <Link to="/sifremi-unuttum" className="baglanti text-sm">
            Şifremi unuttum
          </Link>
        </div>
      </div>

      {hata && (
        <p role="alert" className="uyari-hata">
          {hata}
        </p>
      )}

      <button type="submit" disabled={yukleniyor} className="buton-birincil w-full py-3 text-lg">
        {yukleniyor ? 'Giriş yapılıyor...' : 'Giriş Yap 🚀'}
      </button>
    </AuthKart>
  )
}
