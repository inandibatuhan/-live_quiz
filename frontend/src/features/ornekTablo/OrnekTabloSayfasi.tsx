import { useState, useEffect, type FormEvent } from 'react'
import { listele, ekle, guncelle, sil } from './ornekTabloApi'
import type { OrnekTabloItem, OrnekTabloEkleIstegi } from './tipler'

const BOS_FORM: OrnekTabloEkleIstegi = { baslik: '', aciklama: '', aktifMi: true }

export default function OrnekTabloSayfasi() {
  const [liste, setListe] = useState<OrnekTabloItem[]>([])
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)
  const [basari, setBasari] = useState<string | null>(null)

  // Yeni ekleme formu state'i
  const [form, setForm] = useState<OrnekTabloEkleIstegi>(BOS_FORM)

  // Düzenleme (Update) modu state'i
  const [duzenlenenId, setDuzenlenenId] = useState<string | null>(null)
  const [duzenlenenBaslik, setDuzenlenenBaslik] = useState('')
  const [duzenlenenAciklama, setDuzenlenenAciklama] = useState('')
  const [duzenlenenAktifMi, setDuzenlenenAktifMi] = useState(true)

  async function verileriYukle() {
    setYukleniyor(true)
    setHata(null)
    try {
      const veriler = await listele()
      setListe(veriler)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Kayıtlar yüklenemedi.')
    } finally {
      setYukleniyor(false)
    }
  }

  // Sayfa ilk açıldığında listeyi çek
  useEffect(() => {
    let aktif = true
    listele()
      .then((veriler) => {
        if (aktif) setListe(veriler)
      })
      .catch((err) => {
        if (aktif) setHata(err instanceof Error ? err.message : 'Kayıtlar yüklenemedi.')
      })
    return () => {
      aktif = false
    }
  }, [])

  // 1. EKLEME İŞLEMİ
  async function handleEkle(e: FormEvent) {
    e.preventDefault()
    setHata(null)
    setBasari(null)
    try {
      await ekle(form)
      setBasari('Yeni kayıt başarıyla eklendi!')
      setForm(BOS_FORM)
      await verileriYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Ekleme başarısız.')
    }
  }

  // 2. GÜNCELLEMEYİ BAŞLAT
  function handleDuzenleBaslat(item: OrnekTabloItem) {
    setDuzenlenenId(item.id)
    setDuzenlenenBaslik(item.baslik)
    setDuzenlenenAciklama(item.aciklama || '')
    setDuzenlenenAktifMi(item.aktifMi)
  }

  // 3. GÜNCELLEMEYİ KAYDET
  async function handleGuncelleKaydet(id: string) {
    setHata(null)
    setBasari(null)
    try {
      await guncelle(id, {
        baslik: duzenlenenBaslik,
        aciklama: duzenlenenAciklama,
        aktifMi: duzenlenenAktifMi,
      })
      setBasari('Kayıt başarıyla güncellendi!')
      setDuzenlenenId(null)
      await verileriYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Güncelleme başarısız.')
    }
  }

  // 4. SİLME İŞLEMİ
  async function handleSil(id: string, baslik: string) {
    if (!confirm(`"${baslik}" kaydını silmek istediğinize emin misiniz?`)) return

    setHata(null)
    setBasari(null)
    try {
      await sil(id)
      setBasari('Kayıt başarıyla silindi.')
      await verileriYukle()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Silme başarısız.')
    }
  }

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-8">
      {/* BAŞLIK VE AÇIKLAMA */}
      <div>
        <h1 className="text-3xl font-extrabold text-slate-800">
          Örnek CRUD Sayfası (Şablon)
        </h1>
        <p className="text-slate-600 mt-1">
          Bu sayfa öğrencilerin kendi tablolarına (Quiz, Soru, Ders vb.) uyarlayabileceği çalışan bir
          Ekleme, Listeleme, Güncelleme ve Silme örneğidir.
        </p>
      </div>

      {/* BİLDİRİM MESAJLARI */}
      {basari && (
        <div className="p-4 rounded-xl bg-emerald-50 border border-emerald-200 text-emerald-800 text-sm font-medium">
          ✅ {basari}
        </div>
      )}
      {hata && (
        <div className="p-4 rounded-xl bg-rose-50 border border-rose-200 text-rose-800 text-sm font-medium">
          ❌ {hata}
        </div>
      )}

      {/* 1. YENİ KAYIT EKLEME FORMU */}
      <div className="bg-white p-6 rounded-2xl shadow-sm border border-slate-200">
        <h2 className="text-xl font-bold text-slate-800 mb-4">➕ Yeni Kayıt Ekle</h2>
        <form onSubmit={handleEkle} className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-semibold text-slate-700 mb-1">Başlık *</label>
            <input
              type="text"
              required
              placeholder="Örn: 1. Hafta Quizleri"
              value={form.baslik}
              onChange={(e) => setForm({ ...form, baslik: e.target.value })}
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"
            />
          </div>

          <div>
            <label className="block text-sm font-semibold text-slate-700 mb-1">Açıklama</label>
            <input
              type="text"
              placeholder="Kısa bir açıklama"
              value={form.aciklama || ''}
              onChange={(e) => setForm({ ...form, aciklama: e.target.value })}
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:outline-none"
            />
          </div>

          <div className="md:col-span-2 flex items-center justify-between pt-2">
            <label className="flex items-center space-x-2 cursor-pointer">
              <input
                type="checkbox"
                checked={form.aktifMi}
                onChange={(e) => setForm({ ...form, aktifMi: e.target.checked })}
                className="rounded border-slate-300 text-indigo-600 focus:ring-indigo-500 w-4 h-4"
              />
              <span className="text-sm font-medium text-slate-700">Aktif olarak yayınla</span>
            </label>

            <button
              type="submit"
              className="px-5 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-semibold rounded-lg text-sm transition-all"
            >
              Kaydet
            </button>
          </div>
        </form>
      </div>

      {/* 2. KAYITLARI LİSTELEME TABLOSU */}
      <div className="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
        <div className="p-5 border-b border-slate-100 flex items-center justify-between">
          <h2 className="text-xl font-bold text-slate-800">
            📋 Mevcut Kayıtlar ({liste.length})
          </h2>
          <button
            onClick={verileriYukle}
            className="text-xs font-semibold px-3 py-1.5 rounded-lg border border-slate-200 hover:bg-slate-50 text-slate-600"
          >
            🔄 Yenile
          </button>
        </div>

        {yukleniyor ? (
          <div className="p-8 text-center text-slate-500 font-medium">Yükleniyor...</div>
        ) : liste.length === 0 ? (
          <div className="p-8 text-center text-slate-400">Henüz eklenmiş bir kayıt yok.</div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse text-sm">
              <thead className="bg-slate-50 text-slate-600 uppercase text-xs">
                <tr>
                  <th className="py-3 px-4">Başlık</th>
                  <th className="py-3 px-4">Açıklama</th>
                  <th className="py-3 px-4">Durum</th>
                  <th className="py-3 px-4">Tarih</th>
                  <th className="py-3 px-4 text-right">İşlemler</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {liste.map((item) => (
                  <tr key={item.id} className="hover:bg-slate-50/70 transition-colors">
                    {duzenlenenId === item.id ? (
                      /* DÜZENLEME SATIRI */
                      <>
                        <td className="py-3 px-4">
                          <input
                            type="text"
                            value={duzenlenenBaslik}
                            onChange={(e) => setDuzenlenenBaslik(e.target.value)}
                            className="border border-slate-300 rounded px-2 py-1 text-sm w-full"
                          />
                        </td>
                        <td className="py-3 px-4">
                          <input
                            type="text"
                            value={duzenlenenAciklama}
                            onChange={(e) => setDuzenlenenAciklama(e.target.value)}
                            className="border border-slate-300 rounded px-2 py-1 text-sm w-full"
                          />
                        </td>
                        <td className="py-3 px-4">
                          <label className="flex items-center space-x-1 cursor-pointer">
                            <input
                              type="checkbox"
                              checked={duzenlenenAktifMi}
                              onChange={(e) => setDuzenlenenAktifMi(e.target.checked)}
                            />
                            <span className="text-xs">Aktif</span>
                          </label>
                        </td>
                        <td className="py-3 px-4 text-xs text-slate-400">
                          {new Date(item.olusturulmaTarihi).toLocaleDateString('tr-TR')}
                        </td>
                        <td className="py-3 px-4 text-right space-x-2">
                          <button
                            onClick={() => handleGuncelleKaydet(item.id)}
                            className="px-3 py-1 bg-emerald-600 text-white rounded text-xs font-semibold hover:bg-emerald-700"
                          >
                            Kaydet
                          </button>
                          <button
                            onClick={() => setDuzenlenenId(null)}
                            className="px-3 py-1 bg-slate-200 text-slate-700 rounded text-xs font-semibold hover:bg-slate-300"
                          >
                            Vazgeç
                          </button>
                        </td>
                      </>
                    ) : (
                      /* NORMAL GÖRÜNTÜLEME SATIRI */
                      <>
                        <td className="py-3 px-4 font-semibold text-slate-800">{item.baslik}</td>
                        <td className="py-3 px-4 text-slate-600">{item.aciklama || '-'}</td>
                        <td className="py-3 px-4">
                          {item.aktifMi ? (
                            <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-emerald-100 text-emerald-800">
                              Aktif
                            </span>
                          ) : (
                            <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-slate-100 text-slate-600">
                              Pasif
                            </span>
                          )}
                        </td>
                        <td className="py-3 px-4 text-xs text-slate-400">
                          {new Date(item.olusturulmaTarihi).toLocaleDateString('tr-TR')}
                        </td>
                        <td className="py-3 px-4 text-right space-x-2">
                          <button
                            onClick={() => handleDuzenleBaslat(item)}
                            className="text-xs font-semibold px-2.5 py-1 text-indigo-600 hover:bg-indigo-50 rounded"
                          >
                            ✏️ Düzenle
                          </button>
                          <button
                            onClick={() => handleSil(item.id, item.baslik)}
                            className="text-xs font-semibold px-2.5 py-1 text-rose-600 hover:bg-rose-50 rounded"
                          >
                            🗑️ Sil
                          </button>
                        </td>
                      </>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  )
}
