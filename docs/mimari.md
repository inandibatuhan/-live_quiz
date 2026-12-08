# Proje Mimarisi ve Kodlama Rehberi

Bu proje **"Feature-Folder" (Özellik Bazlı Klasörleme)** mimarisi kullanmaktadır.

---

## 🎯 Neden Herkes Kendi Klasöründe Çalışıyor?
Sınıfta 14 kişi aynı anda çalışırken herkes aynı dosyalara (örneğin `AppDbContext.cs` veya ortak bir `Repository` dosyasına) satır eklemeye çalışırsa sürekli **Git Merge Conflict (Çakışma)** yaşanır.

Bunun önüne geçmek için:
- Her özellik/tablo **`backend/api/Features/`** altında kendi bağımsız klasörüne sahiptir.
- Kimse başka birinin klasörünü veya ortak dosyaları değiştirmek zorunda kalmaz.

---

## 🧱 Katmanlar Nelerdir ve Ne İşe Yarar?

Bir istek tarayıcıdan geldiğinde şu sırayı takip eder:
```text
İstek (HTTP) ──▶ Controller ──▶ Servis ──▶ Repository ──▶ Veritabanı
```

1. **Entity (Varlık):**
   - Veritabanındaki tablonun C# karşılığıdır.
   - Tüm entity'ler `TemelEntity` sınıfından türer (böylece otomatik olarak `Id`, `OlusturulmaTarihi` alır).

2. **Configuration (Tablo Ayarı):**
   - Tablonun kurallarını belirler (Hangi alan zorunlu? Maksimum kaç karakter? Unique mi?).
   - `AppDbContext` bu dosyaları otomatik tanır; `AppDbContext.cs` dosyasına gidip tek tek `DbSet` eklemeniz **gerekmez**.

3. **DTO (Veri Transfer Nesnesi):**
   - Kullanıcıdan gelen (İstek) veya kullanıcıya dönülen (Cevap) verinin şeklidir.
   - *Kural:* Entity nesnesi asla doğrudan kullanıcıya dönülmez veya kullanıcıdan doğrudan entity alınmaz; arada DTO kullanılır.

4. **Repository (Veritabanı Katmanı):**
   - Sadece veritabanı okuma (`SELECT`) ve ekleme (`INSERT`) işlerini yapar.
   - İçinde karmaşık iş kuralları (şifre hashleme, kontroller) **olmaz**.

5. **Servis (İş Mantığı Katmanı):**
   - İş kurallarının çalıştığı yerdir (örn: bu email daha önce kayıtlı mı, şifreyi hashle, hesaplama yap).
   - Controller ile Repository arasında köprüdür.

6. **Controller (API Uç Noktası):**
   - Dış dünyayla (React, Swagger) konuşan kapıdır.
   - Gelen isteği karşılar, servise iletir ve uygun HTTP durum kodunu döner (`201 Created`, `400 Bad Request`, `200 OK`).

---

## 🌟 Örnek Referans: `Features/Kullanici`

Herhangi bir şeye başlamadan önce lütfen **`backend/api/Features/Kullanici/`** klasörünü açıp inceleyin. Orada tam çalışan ve test edilmiş bir örnek vardır:

| Dosya | Açıklama |
|---|---|
| `KullaniciGirisi.cs` | Entity |
| `KullaniciGirisiConfiguration.cs` | Tablo ayarları |
| `Dtos/KayitDto.cs` | İstek DTO'su |
| `Dtos/KayitSonucu.cs` | Cevap DTO'su |
| `IKullaniciRepository.cs` | Veritabanı arayüzü |
| `KullaniciRepository.cs` | Veritabanı sorguları |
| `IKullaniciServis.cs` | Servis arayüzü |
| `KullaniciServis.cs` | İş mantığı (şifre hashleme vb.) |
| `KullaniciController.cs` | `POST /api/kullanici/kayit` uç noktası |
| `KullaniciFeatureExtensions.cs` | Bağımlılık (DI) kayıtları |

Yeni bir tablo eklerken tek yapmanız gereken bu yapıyı kendi tablonuza göre uyarlamaktır.
