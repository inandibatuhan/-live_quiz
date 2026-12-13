import { useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import AuthKart from './AuthKart'
import SifreAlani from './SifreAlani'
import { sifreYenile } from './kullaniciApi'

const EN_AZ = 6

export default function SifreYenileSayfasi() {
  const navigate = useNavigate()
  const [parametreler] = useSearchParams()
  const token = parametreler.get('token') ?? ''
  const [sifre, setSifre] = useState('')
  const [tekrar, setTekrar] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState<string | null>(token ? null : 'Bağlantı eksik veya hatalı.')

  async function gonder(e: FormEvent) {
    e.preventDefault()
    if (sifre !== tekrar) {
      setHata('Şifreler eşleşmiyor.')
      return
    }
    setYukleniyor(true)
    setHata(null)
    try {
      const sonuc = await sifreYenile(token, sifre)
      navigate('/giris', { replace: true, state: { mesaj: `${sonuc.mesaj} 🎉` } })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre güncellenemedi.')
      setYukleniyor(false)
    }
  }

  const eksik = Math.max(0, EN_AZ - sifre.length)

  return (
    <AuthKart
      emoji="🔐"
      baslik="Yeni şifre belirle"
      altBaslik="Hesabın için yeni bir şifre seç"
      onSubmit={gonder}
      altBilgi={
        <>
          Bağlantının süresi mi doldu?{' '}
          <Link to="/sifremi-unuttum" className="baglanti">
            Yeniden iste
          </Link>
        </>
      }
    >
      <div>
        <SifreAlani etiket="Yeni şifre" deger={sifre} onChange={setSifre} autoComplete="new-password" minLength={EN_AZ} />
        <p className={`mt-1 text-xs ${eksik ? 'text-slate-500' : 'text-emerald-600'}`}>
          {eksik ? `En az ${EN_AZ} karakter (${eksik} karakter daha)` : '✔ Şifre uzunluğu uygun'}
        </p>
      </div>
      <SifreAlani etiket="Yeni şifre (tekrar)" deger={tekrar} onChange={setTekrar} autoComplete="new-password" minLength={EN_AZ} />
      {tekrar && sifre !== tekrar && <p className="text-xs text-rose-600">Şifreler eşleşmiyor</p>}

      {hata && (
        <p role="alert" className="uyari-hata">
          {hata}
        </p>
      )}

      <button type="submit" disabled={yukleniyor || !token} className="buton-birincil w-full py-3 text-lg">
        {yukleniyor ? 'Kaydediliyor...' : 'Şifremi Güncelle ✅'}
      </button>
    </AuthKart>
  )
}
