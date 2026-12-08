# 2. Hafta Bireysel Görevi: Quiz Listeleme, Quiz Oluşturma ve Çoktan Seçmeli Soru Ekleme

**Son Teslim & Canlı Kontrol Tarihi:** 8 Aralık Salı (Ders Saati)  
**Değerlendirme:** Bire bir 3-4 dakikalık kod açıklaması ve canlı kod müdahalesi (mutation test).  
**Ön Koşul:** 1. hafta görevi (Login & Register) kendi projenizde çalışıyor olmalı.

---

## 🎯 Görevin Amacı ve Kapsamı

1. Kullanıcı **başarılı giriş yaptığında** otomatik olarak **Quizlerim** ekranına yönlendirilecek.
2. Bu ekranda kullanıcının **oluşturduğu quizler listelenecek** ve bir **"Yeni Quiz Oluştur"** butonu olacak.
3. Bir quize tıklandığında **Quiz Detay** ekranı açılacak; quizin soruları listelenecek ve **yeni soru eklenebilecek**.
4. Bu hafta **sadece çoktan seçmeli** soru türü yapılacak.

```text
[Giriş] ──(başarılı)──▶ [Quizlerim] ──(Yeni Quiz)──▶ [Quiz Oluşturma Formu]
                             │
                             └──(quize tıkla)──▶ [Quiz Detay: sorular + Soru Ekle formu]
```

> **Kural:** Tablolar ve alanlar **`docs/veritabani-semasi.md`** ve **`docs/veritabani_sema/sema_beyaz.jpeg`** şemasına uygun olmalıdır.

---

## 📐 Şemadan Bu Hafta Kullanılacak Tablolar

| Tablo | Alanlar (şemadan) | Bu haftaki not |
|---|---|---|
| **Quiz** | `KullaniciId`, `Baslik`, `Aciklama?`, `KapakGorselId?`, `VarsayilanPuanlamaTuru`, `VarsayilanSureSaniye`, `SilinmeTarihi?` | `KapakGorselId` şimdilik boş |
| **Soru** | `QuizId`, `SoruTuru`, `Metin`, `Sira`, `SureSaniye`, `Puan`, `KlasikCevap?`, `YapayZekaIleMi`, `KaynakBelgeId?`, `SilinmeTarihi?` | `SoruTuru` = `CoktanSecmeli` |
| **Secenek** | `SoruId`, `Metin?`, `GorselId?`, `Sira`, `DogruMu` | `Metin` bu hafta zorunlu |

**İlişkiler ve kısıtlar:**
- `Kullanici 1 ── N Quiz`, `Quiz 1 ── N Soru`, `Soru 1 ── N Secenek`
- `(QuizId, Sira)` ve `(SoruId, Sira)` birlikte **benzersiz** olmalı.
- `KapakGorselId`, `KaynakBelgeId`, `GorselId` → **nullable `Guid?`**, şimdilik **FK kurulmayacak** (Dosya/KaynakBelge tabloları sonraki haftalarda).

---

## 🛠️ BÖLÜM 1: BACKEND

> 💡 `backend/api/Features/OrnekTablo/` şablonunu kopyalayıp uyarlayın. Aşağıdakiler **sadece prototiptir**; gövdeleri siz yazacaksınız.

### 1. Klasörler
```text
backend/api/Features/Quiz/     backend/tests/Features/Quiz/
backend/api/Features/Soru/     backend/tests/Features/Soru/
```

### 2. Enum'lar
```csharp
public enum PuanlamaTuru { Statik, HizaBagli }
public enum SoruTuru { CoktanSecmeli, DogruYanlis, Klasik }
```

### 3. Entity'ler (TemelEntity'den türeyecek)
```csharp
public class Quiz : TemelEntity    { /* şemadaki Quiz alanları + List<Soru> Sorular */ }
public class Soru : TemelEntity    { /* şemadaki Soru alanları + List<Secenek> Secenekler */ }
public class Secenek : TemelEntity { /* şemadaki Secenek alanları */ }
```

### 4. Configuration (her entity için)
Yapılması gerekenler:
- Tablo adı, zorunlu alanlar, maksimum uzunluklar
- İlişkiler (`HasOne/HasMany ... HasForeignKey`), silme davranışı (cascade)
- Benzersiz indeksler: `(QuizId, Sira)`, `(SoruId, Sira)`
- (Opsiyonel) Silinmiş quizleri gizlemek için `HasQueryFilter`

### 5. Migration
```bash
dotnet ef migrations add QuizSoruSecenekEklendi --project backend/api
dotnet ef database update --project backend/api
```

### 6. DTO'lar
| DTO | İçerik |
|---|---|
| `QuizEkleDto` | `KullaniciId`, `Baslik`, `Aciklama?`, `VarsayilanPuanlamaTuru`, `VarsayilanSureSaniye` |
| `QuizDto` | Liste için: `Id`, `Baslik`, `Aciklama`, `SoruSayisi`, `OlusturulmaTarihi` ... |
| `QuizDetayDto` | Quiz bilgileri + `List<SoruDto>` |
| `SoruEkleDto` | `Metin`, `SureSaniye`, `Puan`, `List<SecenekEkleDto>` |
| `SecenekEkleDto` | `Metin`, `DogruMu` |
| `SoruDto` / `SecenekDto` | Listeleme için |

Doğrulamalar (`[Required]`, `[StringLength]`, `[Range]`) DTO'larda yapılmalı.

### 7. Repository ve Servis Prototipleri
```csharp
public interface IQuizRepository
{
    Task EkleAsync(Quiz quiz);
    Task<List<Quiz>> KullaniciyaGoreListeleAsync(Guid kullaniciId);
    Task<Quiz?> SorularlaGetirAsync(Guid quizId);
    Task<bool> VarMiAsync(Guid quizId);
}

public interface IQuizServis
{
    Task<QuizDto> EkleAsync(QuizEkleDto dto);
    Task<List<QuizDto>> ListeleAsync(Guid kullaniciId);
    Task<QuizDetayDto?> DetayGetirAsync(Guid quizId);
}

public interface ISoruRepository
{
    Task EkleAsync(Soru soru);                       // seçenekleriyle birlikte
    Task<int> EnBuyukSiraAsync(Guid quizId);         // hiç soru yoksa 0
    Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId);
}

public interface ISoruServis
{
    Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto);
    Task<List<SoruDto>> ListeleAsync(Guid quizId);
}
```

### 8. İş Kuralları (Servis katmanında)
**Quiz**
- Quiz eklenirken kullanıcı **var olmalı**.
- Listeleme **sadece o kullanıcının** quizlerini, en yeni en üstte getirir.

**Soru (çoktan seçmeli)**
- Quiz **var olmalı**, yoksa hata.
- Seçenek sayısı **2–4** arası olmalı.
- **Tam olarak 1** seçenek doğru olmalı.
- `SoruTuru` her zaman `CoktanSecmeli` atanır.
- `Sira` istemciden alınmaz; **en büyük sıra + 1** olarak otomatik verilir.
- Seçeneklerin `Sira`'sı listedeki sıraya göre 1, 2, 3, 4 olur.
- Soru ve seçenekler **tek seferde** kaydedilir.

### 9. API Uç Noktaları
| Metot | Yol | Açıklama | Başarılı | Hata |
|---|---|---|---|---|
| `GET` | `/api/quizler?kullaniciId={id}` | Kullanıcının quizleri | 200 | — |
| `POST` | `/api/quizler` | Quiz oluştur | 201 | 400 |
| `GET` | `/api/quizler/{quizId}` | Quiz detayı (sorular + seçenekler) | 200 | 404 |
| `GET` | `/api/quizler/{quizId}/sorular` | Quizin soruları (sıralı) | 200 | 404 |
| `POST` | `/api/quizler/{quizId}/sorular` | Çoktan seçmeli soru ekle | 201 | 400 / 404 |

> ⚠️ Token (JWT) sistemi henüz yok; `kullaniciId`, girişte dönen `KullaniciId` değerinden alınır.

`Program.cs` → `AddQuizFeature()` ve `AddSoruFeature()` eklenecek.

### 10. Birim Testler (en az 5)
- [ ] Geçerli quiz eklenir.
- [ ] Listeleme sadece ilgili kullanıcının quizlerini döner.
- [ ] Geçerli soru eklenir, `Sira` otomatik doğru verilir.
- [ ] Doğru seçenek sayısı 1 değilse hata döner, kayıt yapılmaz.
- [ ] Seçenek sayısı 2–4 dışında ise hata döner.
- [ ] Var olmayan quize soru eklenemez.

---

## 🖥️ BÖLÜM 2: FRONTEND

### Klasör Yapısı
```text
frontend/src/features/quiz/   → tipler.ts, quizApi.ts, QuizListeSayfasi.tsx, QuizOlusturSayfasi.tsx, QuizDetaySayfasi.tsx
frontend/src/features/soru/   → tipler.ts, soruApi.ts, SoruEkleFormu.tsx
frontend/src/shared/KorumaliSayfa.tsx
```

### API Fonksiyon Prototipleri
```ts
quizleriListele(kullaniciId: string): Promise<QuizItem[]>
quizOlustur(istek: QuizEkleIstegi): Promise<QuizItem>
quizDetayGetir(quizId: string): Promise<QuizDetay>
soruEkle(quizId: string, istek: SoruEkleIstegi): Promise<SoruItem>
```

### Ekranlar ve Beklenen Davranışlar
| Ekran / Bileşen | Yol | Beklenen |
|---|---|---|
| Giriş Sayfası | `/giris` | Başarılı girişte kullanıcı bilgisini `localStorage`'a kaydet, `/quizler`'e yönlendir |
| `KorumaliSayfa` | — | Giriş yoksa `/giris`'e yönlendirir; quiz sayfalarını sarmalar |
| Quizlerim | `/quizler` | Quiz kartları (başlık, açıklama, soru sayısı, tarih), **"Yeni Quiz Oluştur"** butonu, boş liste mesajı |
| Quiz Oluştur | `/quizler/yeni` | Başlık, açıklama, puanlama türü, varsayılan süre → kaydedince detay sayfasına git |
| Quiz Detay | `/quizler/:quizId` | Sorular sıralı listelenir, doğru seçenek vurgulanır, altta Soru Ekle formu |
| `SoruEkleFormu` | — | Soru metni, süre, puan, 4 seçenek input'u + **radio** ile tek doğru seçimi; kayıttan sonra liste yenilenir; backend hata mesajları gösterilir |

> 🎨 Seçenekleri Kahoot gibi 4 renkte göstermek zorunlu değil, artı puan.

---

## ✅ Teslim Kontrol Listesi

- [ ] `dotnet test backend/live_quiz.sln` → tüm testler yeşil
- [ ] Swagger'da 5 endpoint çalışıyor
- [ ] Giriş → Quizlerim ekranı açılıyor
- [ ] Yeni quiz oluşturulup listede görünüyor
- [ ] Quize çoktan seçmeli soru eklenebiliyor, sorular sırayla listeleniyor
- [ ] Giriş yapmadan `/quizler` → `/giris`'e yönlendiriyor
- [ ] Kodlar kendi GitHub reponuza push edildi

---

## 🎓 Canlı Kontrol Hazırlığı (Örnek Müdahaleler)

* *"Bir soruya en fazla 6 seçenek eklenebilsin."*
* *"Quiz listesinde her quizin toplam puanını göster."*
* *"Aynı quizde aynı metne sahip ikinci soru eklenemesin."*
* *"Quiz listesi başlığa göre alfabetik sıralansın."*
* *"Quize `AktifMi` alanı ekle; pasif quizler listede gri görünsün."*
* *"Soru süresi 10–60 sn arasında olsun."*
* *"Quiz detayında soru silme butonu ekle."*

> 💡 Yeni bir alan eklemek şu zinciri takip eder: **Entity → Configuration → Migration → DTO → Servis → Frontend tipi → Ekran.**
