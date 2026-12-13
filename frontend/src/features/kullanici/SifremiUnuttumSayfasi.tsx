import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import AuthKart from './AuthKart'
import KodKutulari from './KodKutulari'
import SifreAlani from './SifreAlani'
import { sifremiUnuttum, sifreYenile } from './kullaniciApi'

const EN_AZ = 6
const TEKRAR_BEKLEME = 60

/**
 * Sifremi unuttum, 2 adim:
 *  1) E-posta yazilir -> kayitliysa 6 haneli kod e-postayla gelir
 *  2) Kod kutucuklara girilir + yeni sifre belirlenir
 */
export default function SifremiUnuttumSayfasi() {
  const navigate = useNavigate()
  const [adim, setAdim] = useState<'email' | 'kod'>('email')
  const [email, setEmail] = useState('')
  const [kod, setKod] = useState('')
  const [sifre, setSifre] = useState('')
  const [tekrar, setTekrar] = useState('')
  const [bilgi, setBilgi] = useState<string | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [bekleme, setBekleme] = useState(0)

  // "Kodu tekrar gonder" geri sayimi
  useEffect(() => {
    if (bekleme <= 0) return
    const t = setTimeout(() => setBekleme((b) => b - 1), 1000)
    return () => clearTimeout(t)
  }, [bekleme])

  async function kodGonder() {
    setYukleniyor(true)
    setHata(null)
    try {
      const sonuc = await sifremiUnuttum(email)
      setBilgi(sonuc.mesaj)
      setAdim('kod')
      setKod('')
      setBekleme(TEKRAR_BEKLEME)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kod gönderilemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  async function gonder(e: FormEvent) {
    e.preventDefault()
    if (adim === 'email') return kodGonder()

    if (kod.length !== 6) return setHata('6 haneli kodu eksiksiz gir.')
    if (sifre !== tekrar) return setHata('Şifreler eşleşmiyor.')

    setYukleniyor(true)
    setHata(null)
    try {
      const sonuc = await sifreYenile(email, kod, sifre)
      navigate('/giris', { replace: true, state: { mesaj: `${sonuc.mesaj} 🎉`, email } })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Şifre güncellenemedi.')
      setKod('')
      setYukleniyor(false)
    }
  }

  const eksik = Math.max(0, EN_AZ - sifre.length)

  return (
    <AuthKart
      emoji={adim === 'email' ? '🔑' : '📬'}
      baslik={adim === 'email' ? 'Şifreni mi unuttun?' : 'E-postanı kontrol et'}
      altBaslik={
        adim === 'email' ? 'E-postanı yaz, sana 6 haneli sıfırlama kodu gönderelim' : `Kodu ${email} adresine gönderdik`
      }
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
      {/* Adim gostergesi */}
      <ol className="flex items-center gap-2 text-xs font-bold">
        {['E-posta', 'Kod ve yeni şifre'].map((ad, i) => {
          const aktif = (adim === 'email' ? 0 : 1) >= i
          return (
            <li key={ad} className="flex flex-1 items-center gap-2">
              <span
                className={`flex h-6 w-6 shrink-0 items-center justify-center rounded-full ${
                  aktif ? 'bg-gradient-to-br from-violet-600 to-fuchsia-500 text-white' : 'bg-violet-100 text-violet-400'
                }`}
              >
                {i + 1}
              </span>
              <span className={aktif ? 'text-slate-700' : 'text-slate-400'}>{ad}</span>
              {i === 0 && <span className="h-0.5 flex-1 rounded bg-violet-100" />}
            </li>
          )
        })}
      </ol>

      {adim === 'email' ? (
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
      ) : (
        <>
          {bilgi && !hata && <p className="uyari-basari">{bilgi}</p>}
          <div>
            <span className="etiket mb-2 text-center">Sıfırlama kodu</span>
            <KodKutulari deger={kod} onChange={setKod} hatali={!!hata && kod.length === 0} />
            <div className="mt-2 flex justify-between text-xs">
              <button type="button" onClick={() => setAdim('email')} className="font-semibold text-slate-500 hover:text-violet-700">
                ← E-postayı değiştir
              </button>
              <button
                type="button"
                disabled={bekleme > 0 || yukleniyor}
                onClick={kodGonder}
                className="font-bold text-fuchsia-600 hover:underline disabled:text-slate-400 disabled:no-underline"
              >
                {bekleme > 0 ? `Tekrar gönder (${bekleme} sn)` : 'Kodu tekrar gönder'}
              </button>
            </div>
          </div>
          <div>
            <SifreAlani etiket="Yeni şifre" deger={sifre} onChange={setSifre} autoComplete="new-password" minLength={EN_AZ} />
            <p className={`mt-1 text-xs ${eksik ? 'text-slate-500' : 'text-emerald-600'}`}>
              {eksik ? `En az ${EN_AZ} karakter (${eksik} karakter daha)` : '✔ Şifre uzunluğu uygun'}
            </p>
          </div>
          <SifreAlani etiket="Yeni şifre (tekrar)" deger={tekrar} onChange={setTekrar} autoComplete="new-password" minLength={EN_AZ} />
          {tekrar && sifre !== tekrar && <p className="text-xs text-rose-600">Şifreler eşleşmiyor</p>}
        </>
      )}

      {hata && (
        <p role="alert" className="uyari-hata">
          {hata}
        </p>
      )}

      <button type="submit" disabled={yukleniyor} className="buton-birincil w-full py-3 text-lg">
        {yukleniyor ? 'Lütfen bekle...' : adim === 'email' ? 'Kod Gönder 📨' : 'Şifremi Güncelle ✅'}
      </button>
    </AuthKart>
  )
}
