import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import AuthKart from './AuthKart'
import { sifremiUnuttum, type SifremiUnuttumSonucu } from './kullaniciApi'

export default function SifremiUnuttumSayfasi() {
  const [email, setEmail] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)
  const [sonuc, setSonuc] = useState<SifremiUnuttumSonucu | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      setSonuc(await sifremiUnuttum(email))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'İstek gönderilemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  // Gelistirme baglantisi tam adres olarak gelir; uygulama ici yonlendirme icin yolu al
  const yenilemeYolu = sonuc?.gelistirmeBaglantisi
    ? new URL(sonuc.gelistirmeBaglantisi).pathname + new URL(sonuc.gelistirmeBaglantisi).search
    : null

  return (
    <AuthKart
      emoji="🔑"
      baslik="Şifreni mi unuttun?"
      altBaslik="E-postanı yaz, sana şifre yenileme bağlantısı oluşturalım"
      onSubmit={gonder}
      altBilgi={
        <>
          Şifreni hatırladın mı?{' '}
          <Link to="/giris" className="baglanti">
            Giriş yap
          </Link>
        </>
      }
    >
      {sonuc ? (
        <div className="space-y-4">
          <p role="status" className="uyari-basari">
            {sonuc.mesaj}
          </p>
          {yenilemeYolu && (
            <div className="rounded-xl border-2 border-dashed border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
              <p className="font-bold">🛠️ Geliştirme modu</p>
              <p className="mt-1">
                E-posta sunucusu olmadığı için bağlantı burada gösteriliyor (ayrıca API loguna yazıldı). 30 dakika
                geçerli, tek kullanımlık.
              </p>
              <Link to={yenilemeYolu} className="buton-vurgu mt-3 w-full">
                Şifremi Yenile →
              </Link>
            </div>
          )}
        </div>
      ) : (
        <>
          <label className="block">
            <span className="etiket">E-posta</span>
            <input
              type="email"
              required
              autoFocus
              autoComplete="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="ornek@okul.edu.tr"
              className="girdi"
            />
          </label>
          {hata && (
            <p role="alert" className="uyari-hata">
              {hata}
            </p>
          )}
          <button type="submit" disabled={yukleniyor} className="buton-birincil w-full py-3 text-lg">
            {yukleniyor ? 'Gönderiliyor...' : 'Bağlantı Gönder 📨'}
          </button>
        </>
      )}
    </AuthKart>
  )
}
