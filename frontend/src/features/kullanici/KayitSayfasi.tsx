import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import AuthKart from './AuthKart'
import SifreAlani from './SifreAlani'
import { kayitOl } from './kullaniciApi'
import type { KayitIstegi } from './tipler'

const BOS_FORM: KayitIstegi = { ad: '', soyad: '', email: '', sifre: '' }
const EN_AZ_SIFRE = 6

export default function KayitSayfasi() {
  const navigate = useNavigate()
  const [form, setForm] = useState<KayitIstegi>(BOS_FORM)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  function alanDegistir(alan: keyof KayitIstegi, deger: string) {
    setForm({ ...form, [alan]: deger })
  }

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setHata(null)
    try {
      const sonuc = await kayitOl(form)
      // Giris sayfasina e-posta hazir dolu gider; kullanici sadece sifresini yazar
      navigate('/giris', {
        replace: true,
        state: { mesaj: `${sonuc.mesaj} 🎉 Şimdi giriş yapabilirsin.`, email: form.email.trim() },
      })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayit sirasinda hata olustu')
      setYukleniyor(false)
    }
  }

  const sifreKisa = form.sifre.length > 0 && form.sifre.length < EN_AZ_SIFRE

  return (
    <AuthKart
      emoji="✨"
      baslik="Aramıza katıl!"
      altBaslik="Ücretsiz hesap oluştur, ilk quizini hazırla"
      onSubmit={gonder}
      altBilgi={
        <>
          Zaten hesabın var mı?{' '}
          <Link to="/giris" className="baglanti">
            Giriş yap
          </Link>
        </>
      }
    >
      <div className="grid grid-cols-2 gap-3">
        <label className="block">
          <span className="etiket">Ad</span>
          <input
            required
            autoFocus
            autoComplete="given-name"
            maxLength={100}
            value={form.ad}
            onChange={(e) => alanDegistir('ad', e.target.value)}
            className="girdi"
          />
        </label>
        <label className="block">
          <span className="etiket">Soyad</span>
          <input
            required
            autoComplete="family-name"
            maxLength={100}
            value={form.soyad}
            onChange={(e) => alanDegistir('soyad', e.target.value)}
            className="girdi"
          />
        </label>
      </div>

      <label className="block">
        <span className="etiket">E-posta</span>
        <input
          type="email"
          required
          autoComplete="email"
          maxLength={256}
          value={form.email}
          onChange={(e) => alanDegistir('email', e.target.value)}
          placeholder="ornek@okul.edu.tr"
          className="girdi"
        />
      </label>

      <div>
        <SifreAlani
          etiket="Şifre"
          deger={form.sifre}
          onChange={(deger) => alanDegistir('sifre', deger)}
          autoComplete="new-password"
          minLength={EN_AZ_SIFRE}
        />
        <p className={`mt-1 text-xs ${sifreKisa ? 'text-rose-600' : 'text-slate-500'}`}>
          En az {EN_AZ_SIFRE} karakter{sifreKisa && ` (${EN_AZ_SIFRE - form.sifre.length} karakter daha)`}
        </p>
      </div>

      {hata && (
        <p role="alert" className="uyari-hata">
          {hata}
        </p>
      )}

      <button type="submit" disabled={yukleniyor} className="buton-vurgu w-full py-3 text-lg">
        {yukleniyor ? 'Kaydediliyor...' : 'Kayıt Ol 🎉'}
      </button>
    </AuthKart>
  )
}
