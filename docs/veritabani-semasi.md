# Live Quiz – Veritabanı Şeması v3 (Sadece Görsel Destekli)

## Değişiklik Özeti (v2 → v3)
- **Video, ses ve harici link (YouTube) desteği kaldırıldı.** Sadece görsel (resim) desteklenir.
- `Medya` tablosu sadeleşti ve orijinal diyagramdaki ada döndü: **`Dosya`** (`Tur: Gorsel | Belge`). Belge türü yalnızca AI ile soru üretimi için yüklenen PDF/DOCX/TXT dosyaları içindir, oyunda gösterilmez.
- `SoruMedya` → **`SoruGorsel`**: video alanları (başlangıç/bitiş saniyesi, otomatik oynatma) kaldırıldı.
- Soru metni içine görsel yerleştirme için **seçenekler ve öneri** eklendi (bölüm 3).

---

## 1. Gereksinim → Tablo Analizi
| Gereksinim | Karşılayan tablolar / alanlar |
|---|---|
| Üyelik, giriş, e-posta doğrulama, şifre sıfırlama | `Kullanici`, `KullaniciBilgisi`, `YenilemeTokeni`, `EpostaDogrulama` |
| Herkes host olabilir | `Quiz.KullaniciId`, `Oturum.HostKullaniciId` |
| Üyeliksiz katılım | `GeciciKullanici`, `OturumKatilimcisi.GeciciKullaniciId` |
| Soru türleri (çoktan seçmeli, doğru/yanlış, klasik) | `Soru.SoruTuru`, `Secenek`, `Soru.KlasikCevap` |
| **Soru metni içinde görsel** | `Soru.Metin` (Markdown + `gorsel:{id}`), `SoruGorsel`, `Dosya` |
| **Seçenekte görsel** | `Secenek.GorselId` |
| Quiz kapak resmi / profil resmi | `Quiz.KapakGorselId`, `KullaniciBilgisi.ProfilGorselId` |
| Belgeden AI ile soru üretimi | `Dosya (Tur=Belge)` + `KaynakBelge`, `Soru.KaynakBelgeId`, `Soru.YapayZekaIleMi` |
| Klasik cevapların AI ile kontrolü | `OturumCevabi.DegerlendirmeDurumu`, `YapayZekaPuani`, `YapayZekaGeriBildirimi` |
| Bir quizin birden çok oturumu | `Quiz 1–N Oturum` |
| QR / kod ile giriş | `Oturum.KatilimKodu` (QR bu koddan üretilir, ayrıca saklanmaz) |
| Zamanlı / manuel ilerleme | `Oturum.IlerlemeTuru`, `Soru.SureSaniye`, `OturumSorusu.BaslamaZamani/BitisZamani` |
| Hıza bağlı / statik puan | `Oturum.PuanlamaTuru`, `OturumCevabi.CevapSuresiMs`, `KazanilanPuan` |
| Soru istatistikleri | `OturumSorusu` + `OturumCevabi` |
| Katılımcı sıralaması | `OturumKatilimcisi.ToplamPuan` |

**Ortak kural:** Tüm tablolar `TemelEntity`'den türer → `Id (uuid)`, `OlusturulmaTarihi`, `GuncellenmeTarihi?`. Soft delete gereken tablolarda `SilinmeTarihi?`.

---

## 2. Tam Şema (Görsel Diyagram ve ER Modeli)

### Şema Görseli
![Veritabanı Şeması](veritabani_sema/veritabani_sema.jpeg)
*(Açık tema için alternatif: [sema_beyaz.jpeg](veritabani_sema/sema_beyaz.jpeg))*

### İlişkisel ER Diyagramı (Mermaid)

```mermaid
erDiagram
    Kullanici ||--o| KullaniciBilgisi : "profil"
    Kullanici ||--o{ YenilemeTokeni : "tokenlar"
    Kullanici ||--o{ Quiz : "olusturur"
    Kullanici ||--o{ Dosya : "yukler"
    Kullanici ||--o{ Oturum : "host eder"
    Kullanici |o--o{ OturumKatilimcisi : "uye olarak katilir"
    GeciciKullanici |o--o{ OturumKatilimcisi : "misafir olarak katilir"
    KullaniciBilgisi |o--o| Dosya : "profil gorseli"

    Quiz ||--o{ Soru : "icerir"
    Quiz |o--o| Dosya : "kapak gorseli"
    Quiz ||--o{ KaynakBelge : "AI kaynagi"
    KaynakBelge ||--|| Dosya : "belge dosyasi"
    KaynakBelge |o--o{ Soru : "uretir"

    Soru ||--o{ Secenek : "secenekler"
    Soru ||--o{ SoruGorsel : "metindeki gorseller"
    Dosya ||--o{ SoruGorsel : "kullanilir"
    Secenek |o--o| Dosya : "secenek gorseli"

    Quiz ||--o{ Oturum : "oturumlar"
    Oturum ||--o{ OturumKatilimcisi : "katilimcilar"
    Oturum ||--o{ OturumSorusu : "sorulan sorular"
    Soru ||--o{ OturumSorusu : "sorulur"
    OturumSorusu ||--o{ OturumCevabi : "cevaplar"
    OturumKatilimcisi ||--o{ OturumCevabi : "verir"
    Secenek |o--o{ OturumCevabi : "secilir"

    Kullanici {
        uuid Id PK
        string KullaniciAdi UK
        string Email UK
        datetime EmailDogrulanmaTarihi "nullable"
        string SifreHash
        datetime OlusturulmaTarihi
        datetime GuncellenmeTarihi "nullable"
        datetime SilinmeTarihi "nullable"
    }
    KullaniciBilgisi {
        uuid Id PK
        uuid KullaniciId FK,UK
        string Ad
        string Soyad
        string OkulNo "nullable"
        string Telefon "nullable"
        uuid ProfilGorselId FK "nullable"
    }
    YenilemeTokeni {
        uuid Id PK
        uuid KullaniciId FK
        string TokenHash UK
        datetime BitisTarihi
        datetime KullanilmaTarihi "nullable"
        datetime IptalTarihi "nullable"
    }
    EpostaDogrulama {
        uuid Id PK
        string Email
        enum Amac "Kayit|Giris|SifreSifirlama"
        string TokenHash
        datetime BitisTarihi
        datetime KullanilmaTarihi "nullable"
    }
    GeciciKullanici {
        uuid Id PK
        string TakmaAd
        datetime SilinmeTarihi "nullable"
    }
    Dosya {
        uuid Id PK
        uuid YukleyenKullaniciId FK
        enum Tur "Gorsel|Belge"
        string DepolamaAnahtari "sunucudaki yol"
        string OrijinalAd
        string IcerikTuru "MIME"
        bigint BoyutByte
        int Genislik "nullable, gorsel"
        int Yukseklik "nullable, gorsel"
        string KucukResimAnahtari "nullable"
        string AltMetin "nullable, erisilebilirlik"
        string Sha256 "ayni dosyayi tekrar saklamaz"
        datetime SilinmeTarihi "nullable"
    }
    Quiz {
        uuid Id PK
        uuid KullaniciId FK
        string Baslik
        string Aciklama "nullable"
        uuid KapakGorselId FK "nullable"
        enum VarsayilanPuanlamaTuru
        int VarsayilanSureSaniye
        datetime SilinmeTarihi "nullable"
    }
    KaynakBelge {
        uuid Id PK
        uuid QuizId FK
        uuid DosyaId FK
        text CikarilanMetin "nullable"
        enum Durum "Yuklendi|Isleniyor|Tamamlandi|Hata"
        string Saglayici "Gemini|HuggingFace"
        string Model
        string HataMesaji "nullable"
    }
    Soru {
        uuid Id PK
        uuid QuizId FK
        enum SoruTuru "CoktanSecmeli|DogruYanlis|Klasik"
        text Metin "Markdown, gorsel tokenlari icerebilir"
        int Sira
        int SureSaniye
        int Puan
        text KlasikCevap "nullable, AI rubrigi"
        bool YapayZekaIleMi
        uuid KaynakBelgeId FK "nullable"
        datetime SilinmeTarihi "nullable"
    }
    SoruGorsel {
        uuid Id PK
        uuid SoruId FK
        uuid DosyaId FK
    }
    Secenek {
        uuid Id PK
        uuid SoruId FK
        text Metin "nullable, sadece gorsel olabilir"
        uuid GorselId FK "nullable"
        int Sira
        bool DogruMu
    }
    Oturum {
        uuid Id PK
        uuid QuizId FK
        uuid HostKullaniciId FK
        string KatilimKodu "6 hane, aktiflerde UK"
        enum Durum "Lobi|SoruAktif|SoruSonucu|Tamamlandi|Iptal"
        enum PuanlamaTuru "Statik|HizaBagli"
        enum IlerlemeTuru "Manuel|Zamanli"
        int AktifSoruSirasi
        datetime BaslamaTarihi "nullable"
        datetime BitisTarihi "nullable"
        datetime SilinmeTarihi "nullable"
    }
    OturumKatilimcisi {
        uuid Id PK
        uuid OturumId FK
        uuid KullaniciId FK "nullable"
        uuid GeciciKullaniciId FK "nullable"
        string TakmaAd "oturumda UK"
        int ToplamPuan
        string BaglantiId "nullable, SignalR"
        datetime AyrilmaTarihi "nullable"
    }
    OturumSorusu {
        uuid Id PK
        uuid OturumId FK
        uuid SoruId FK
        int Sira
        datetime BaslamaZamani
        datetime BitisZamani "nullable"
    }
    OturumCevabi {
        uuid Id PK
        uuid OturumSorusuId FK
        uuid OturumKatilimcisiId FK
        uuid SecenekId FK "nullable"
        text KlasikCevapMetni "nullable"
        int CevapSuresiMs
        bool DogruMu "nullable"
        enum DegerlendirmeDurumu "Gerekmiyor|Bekliyor|Tamamlandi|Hata"
        decimal YapayZekaPuani "nullable, 0-1"
        text YapayZekaGeriBildirimi "nullable"
        int KazanilanPuan
    }
```

### Modül bazlı görünüm
```mermaid
flowchart LR
  subgraph Kimlik["Kimlik"]
    K[Kullanici] --- KB[KullaniciBilgisi]
    K --- YT[YenilemeTokeni]
    ED[EpostaDogrulama]
    GK[GeciciKullanici]
  end
  subgraph Icerik["Quiz İçeriği"]
    Q[Quiz] --- S[Soru] --- SC[Secenek]
    S --- SG[SoruGorsel]
  end
  subgraph DosyaM["Dosya & AI"]
    D[Dosya]
    KBel[KaynakBelge]
  end
  subgraph Canli["Canlı Oturum"]
    O[Oturum] --- OK[OturumKatilimcisi]
    O --- OS[OturumSorusu] --- OC[OturumCevabi]
  end
  SG --> D
  SC --> D
  Q --> D
  KB --> D
  KBel --> D
  KBel --> S
  Q --> O
  K --> OK
  GK --> OK
  S --> OS
  OK --> OC
```

> [!NOTE]
> Toplam **15 tablo**: Kullanici, KullaniciBilgisi, YenilemeTokeni, EpostaDogrulama, GeciciKullanici, Dosya, Quiz, KaynakBelge, Soru, SoruGorsel, Secenek, Oturum, OturumKatilimcisi, OturumSorusu, OturumCevabi.

---

## 3. Görseli Soru Metninin İçine Yerleştirme – Seçenekler

Amaç: "Aşağıdaki devrede **[görsel]** R1 direncinden geçen akım kaçtır?" gibi, görselin metnin **arasında** (başında, ortasında, sonunda) ve istenirse birden fazla görselle yer alabilmesi.

### Seçenek A – Ayrı alan (metin içinde değil)
`Soru.Metin` düz metin; görseller `SoruGorsel` tablosunda `Sira` + `Yerlesim (Ust|Alt)` ile metnin üstünde/altında gösterilir.
- ✅ En basit; XSS riski yok; editör sadece bir dosya seçici.
- ❌ Görsel metnin **arasına** konamaz; gereksinimi tam karşılamaz.

### Seçenek B – Markdown + görsel token'ı ⭐ (önerilen)
`Soru.Metin` **Markdown** olarak saklanır; görsel, URL yerine **dosya Id'si** ile referanslanır:
```markdown
Aşağıdaki devrede **R1** direncinden geçen akım kaçtır?

![Devre şeması](gorsel:3f2a9c1e-5b7d-4e8a-9f10-2c3d4e5f6a7b)

*İpucu:* Ohm yasasını kullanın.
```
- Editör: textarea + küçük araç çubuğu (Kalın, İtalik, **Görsel ekle**) + canlı önizleme. "Görsel ekle" → dosya yüklenir → dönen Id ile imlecin olduğu yere `![](gorsel:{id})` eklenir. Sürükle-bırak ve panodan yapıştırma (Ctrl+V) da aynı akışı tetikler.
- Görüntüleme: `react-markdown`; özel `img` bileşeni `gorsel:{id}` → `/api/dosyalar/{id}/icerik` adresine çevirir.
- ✅ Görsel metnin herhangi bir yerine, birden fazla kez konabilir.
- ✅ Metin okunabilir kalır; AI hem üretirken hem değerlendirirken Markdown'ı kolayca anlar/üretir.
- ✅ Güvenli: `react-markdown` ham HTML'i varsayılan olarak çalıştırmaz; sadece `gorsel:` şemasına izin verilir.
- ✅ Bonus: kalın/italik, liste, kod bloğu ve (opsiyonel) `remark-math` + `rehype-katex` ile **matematik formülleri** (`$x^2$`) – ders soruları için çok kullanışlı.
- ✅ URL değil Id saklandığı için depolama yeri değişse de içerik bozulmaz.
- ❌ Host'un çok basit bir Markdown sözdizimi görmesi gerekir (önizleme ile tolere edilir).

### Seçenek C – Zengin metin editörü (WYSIWYG: TipTap / Lexical / Quill)
Word benzeri editör; görsel sürükle-bırak ile metnin içine konur. İçerik **HTML** veya editörün **JSON** formatında saklanır.
- ✅ En kullanıcı dostu deneyim.
- ❌ HTML saklanırsa **XSS riski** → sunucuda `HtmlSanitizer` (Ganss.Xss) ve istemcide `DOMPurify` zorunlu.
- ❌ JSON saklanırsa editöre bağımlı olunur; AI için metne dönüştürme katmanı gerekir.
- ❌ Bağımlılık ve öğrenme maliyeti yüksek; 5 haftalık ders projesi için ağır.

### Seçenek D – Blok tabanlı içerik
Soru içeriği sıralı bloklardan oluşur: `[{tur:"metin", deger:"..."}, {tur:"gorsel", dosyaId:"..."}, {tur:"metin", ...}]`. `jsonb` sütunu veya `SoruIcerikBlogu (SoruId, Sira, Tur, Metin?, DosyaId?)` tablosu.
- ✅ Tam yapısal, güvenli, ayrıştırma (parse) yok, ilişkisel bütünlük kolay.
- ❌ Editör tamamen özel yazılmalı (blok ekle/sil/sırala); satır içi (inline) biçimlendirme zor.
- ❌ AI üretimi ve değerlendirmesinde ek dönüşüm gerekir.

### Karşılaştırma
| Kriter | A – Ayrı alan | **B – Markdown** | C – WYSIWYG | D – Blok |
|---|---|---|---|---|
| Görsel metnin içinde | ❌ | ✅ | ✅ | ✅ (paragraf arası) |
| Uygulama zorluğu | Çok kolay | **Kolay** | Zor | Orta |
| Güvenlik (XSS) | Güvenli | **Güvenli** | Sanitizer şart | Güvenli |
| AI ile uyum | İyi | **Çok iyi** | Zayıf | Orta |
| Kullanıcı deneyimi | Basit | **İyi (önizleme ile)** | En iyi | İyi |
| Formül desteği | ❌ | **✅ (KaTeX)** | Eklenti | Ek blok |

### Önerilen tasarım (Seçenek B) – ayrıntılar

```mermaid
sequenceDiagram
  participant H as Host (Editör)
  participant API as Backend
  participant DB as PostgreSQL
  H->>API: POST /api/dosyalar (gorsel.png)
  API->>DB: Dosya kaydı (Tur=Gorsel)
  API-->>H: { id, url }
  H->>H: Metne ![](gorsel:id) ekle, önizle
  H->>API: PUT /api/sorular/{id} { metin }
  API->>API: Metindeki gorsel:{id} tokenlarını ayrıştır, sahiplik doğrula
  API->>DB: Soru.Metin kaydet + SoruGorsel senkronize et
```

1. **`SoruGorsel` tablosu artık bir "indeks"tir:** Soru kaydedilirken servis, metindeki tüm `gorsel:{guid}` referanslarını regex ile bulur ve `SoruGorsel` kayıtlarını ekler/siler. Bu sayede:
   - Bir görselin hangi sorularda kullanıldığı bilinir (silme engeli, temizlik).
   - Var olmayan veya **başka kullanıcıya ait** görsel Id'si yazılırsa kayıt reddedilir.
   - Canlı oyunda ön yükleme listesi DB'den hazır gelir.
   ```csharp
   private static readonly Regex GorselRegex =
       new(@"!\[[^\]]*\]\(gorsel:(?<id>[0-9a-fA-F-]{36})\)", RegexOptions.Compiled);
   ```
2. **Seçenekler:** Kısa oldukları için Markdown'a gerek yok → `Secenek.Metin` (düz metin) + tek `Secenek.GorselId`. Kural: Metin veya GorselId'den en az biri dolu.
3. **Kısıtlar:** `Soru.Metin` en fazla ~4000 karakter, soru başına en fazla 3 görsel (servis kuralı).
4. **Ham HTML yasak:** Backend `<` ile başlayan HTML etiketlerini reddeder veya kaçışlar; frontend `rehype-raw` **kullanmaz**.

---

## 4. Görsel Desteği İçin Gerekli Düzenlemeler

### 4.1 Desteklenen dosyalar
| Tür | MIME | Maks. boyut | Not |
|---|---|---|---|
| Görsel | image/jpeg, image/png, image/webp, image/gif | 5 MB | Uzun kenar 1920 px'e küçültülür, 400 px thumbnail üretilir (`SixLabors.ImageSharp`); EXIF (konum vb.) silinir |
| Belge (sadece AI) | application/pdf, .docx, text/plain | 20 MB | Oyunda gösterilmez |

SVG kabul edilmez (içinde script olabilir).

### 4.2 Backend
1. **Depolama soyutlaması** – ders kapsamında yerel disk, ileride bulut:
   ```csharp
   public interface IDosyaDepolama
   {
       Task<string> KaydetAsync(Stream icerik, string uzanti, CancellationToken ct); // → DepolamaAnahtari
       Task<Stream> AcAsync(string anahtar, CancellationToken ct);
       Task SilAsync(string anahtar, CancellationToken ct);
   }
   // YerelDosyaDepolama → uploads/{yyyy}/{MM}/{guid}.{ext}  (docker volume)
   ```
2. **Endpoint'ler**
   | Metot | Yol | Açıklama |
   |---|---|---|
   | POST | `/api/dosyalar` (multipart) | Görsel/belge yükle → `{ id, url, kucukUrl, genislik, yukseklik }` |
   | GET | `/api/dosyalar/{id}/icerik` | Görseli döndürür (`Cache-Control: public, max-age=31536000, immutable`) |
   | GET | `/api/dosyalar/{id}/kucuk` | Thumbnail |
   | DELETE | `/api/dosyalar/{id}` | Soft delete; bir soruda/seçenekte kullanılıyorsa 409 |
   - Soru/seçenek DTO'larında dosya değil **Id** gönderilir (önce yükle, sonra referansla).
3. **Doğrulama/güvenlik:** İçerik imzası (magic bytes) kontrolü, `[RequestSizeLimit]`, dosya adı Guid, sadece sahibi düzenler.
4. **Temizlik:** `BackgroundService` hiçbir yere bağlanmamış ve 24 saatten eski görselleri siler.

### 4.3 Frontend
- `GorselYukleyici`: dosya seç / sürükle-bırak / Ctrl+V yapıştır, önizleme, ilerleme çubuğu, istemci tarafı tür/boyut kontrolü.
- `SoruMetniEditoru`: textarea + araç çubuğu (Kalın, İtalik, Görsel, Formül) + canlı önizleme sekmesi. Hafif hazır alternatif: `@uiw/react-md-editor` (özel görsel düğmesiyle).
- `SoruMetni` (görüntüleyici): `react-markdown` + `remark-gfm` (+ opsiyonel `remark-math`/`rehype-katex`), özel `img` bileşeni (`gorsel:` → API URL, `loading="lazy"`, tıklayınca büyüt).
- Oyuncu ekranında görselli seçenekler 2×2 ızgarada resimli kart olarak gösterilir.

### 4.4 Canlı oyun (SignalR)
- `SoruBasladi` olayında metin olduğu gibi (token'larla) ve **URL eşlemesi** gönderilir; görsel verisi SignalR'dan gitmez:
  ```json
  { "soruId": "...", "metin": "Devrede ... ![](gorsel:3f2a...)", "bitisZamani": "...",
    "gorseller": { "3f2a...": "/api/dosyalar/3f2a.../icerik" },
    "secenekler": [{ "id": "...", "metin": null, "gorselUrl": "/api/dosyalar/456.../kucuk" }] }
  ```
- **Ön yükleme:** Lobide ve her soru sonucunda bir sonraki sorunun görselleri (`SoruGorsel` + `Secenek.GorselId`) tarayıcıda önceden yüklenir → hız puanı ağ gecikmesinden etkilenmez.
- Host ekranında soru metni + görseller büyük; oyuncu ekranında varsayılan olarak sadece şıklar (Kahoot davranışı), istenirse metin de gösterilir.

### 4.5 Yapay zeka
- **Soru üretimi:** AI'dan Markdown formatında metin istenir (görsel token'ı üretmez).
- **Klasik cevap değerlendirme:** Soruda görsel varsa
  - Gemini (çok modlu): görseller de istek içine eklenir.
  - Hugging Face (metin modeli): `![..](gorsel:..)` → `[Görsel: {AltMetin}]` olarak sadeleştirilir; bu yüzden **AltMetin** alanının doldurulması teşvik edilir.
- (Opsiyonel) Belge yerine **görselden soru üretimi** Gemini ile mümkündür.

---

## 5. İndeksler ve Kısıtlar
| Tablo | Kısıt |
|---|---|
| Kullanici | UK `Email`, UK `KullaniciAdi` (silinmemişler için filtered index) |
| KullaniciBilgisi | UK `KullaniciId` (1–1) |
| Oturum | UK `KatilimKodu` WHERE `Durum NOT IN (Tamamlandi, Iptal)` |
| OturumKatilimcisi | UK (`OturumId`, `TakmaAd`); CHECK: `KullaniciId` ve `GeciciKullaniciId`'den tam olarak biri dolu |
| OturumSorusu | UK (`OturumId`, `SoruId`) |
| OturumCevabi | UK (`OturumSorusuId`, `OturumKatilimcisiId`) |
| Soru | IX (`QuizId`, `Sira`) |
| SoruGorsel | UK (`SoruId`, `DosyaId`) |
| Secenek | IX (`SoruId`, `Sira`); CHECK: `Metin IS NOT NULL OR GorselId IS NOT NULL` |
| Dosya | IX `Sha256`, IX `YukleyenKullaniciId` |
| Silme davranışı | Quiz → Soru → Secenek/SoruGorsel: Cascade; Dosya'ya giden FK'lar: Restrict; oturum verileri soft delete |

## 6. Orijinal Diyagramla Farklar
| Orijinal | Yeni | Gerekçe |
|---|---|---|
| `Files (user_id, path_file, soru_id)` | `Dosya` (+ `SoruGorsel`, `Secenek.GorselId`, `KaynakBelge`) | Metin içi çoklu görsel, seçenek görseli, AI belge durumu |
| `Question.desc` | `Soru.Metin` (Markdown) | Görsel ve biçimlendirme |
| FK'lar `int` | Tümü `uuid` | Id'ler Guid |
| `Quiz.puanlama` | `Oturum.PuanlamaTuru` (+ Quiz'de varsayılan) | Her oturum farklı ayarlanabilir |
| `Session` | + `KatilimKodu`, `IlerlemeTuru`, `AktifSoruSirasi`, `HostKullaniciId` | QR/kod girişi, manuel/zamanlı ilerleme |
| — | `OturumSorusu` (yeni) | Gerçek başlama/bitiş zamanı → hız puanı ve istatistik |
| `Session_User (user_id, is_temp)` | `OturumKatilimcisi (KullaniciId?, GeciciKullaniciId?, TakmaAd, ToplamPuan)` | Gerçek FK, sıralama |
| `SessionAnswers` | `OturumCevabi` (+ süre, klasik cevap, AI alanları, kazanılan puan) | Hız puanı, AI değerlendirme |
| `EmailChallanges.purpose: checkout` | `Kayit` | Yazım düzeltmesi |

## 7. Görev Planına Etkisi
| Hafta / Görev | Değişiklik |
|---|---|
| 1 / G-06 | `Soru` + `SoruGorsel` entity; kaydederken metindeki token'lardan `SoruGorsel` senkronizasyonu + birim testi |
| 1 / G-07 | `Secenek.GorselId` + "metin veya görsel" kuralı |
| 1 / G-08 | `Dosya` entity + `IDosyaDepolama` (yerel) + yükleme/okuma endpoint'leri (sadece görsel + belge) |
| 2 | `GorselYukleyici`, `SoruMetniEditoru` (Markdown + önizleme), `SoruMetni` görüntüleyici, thumbnail üretimi |
| 3 | Canlı oyunda görsel URL eşlemesi ve ön yükleme |
| 4 | `KaynakBelge` + AI soru üretimi; görselli klasik soruların AI değerlendirmesi |
