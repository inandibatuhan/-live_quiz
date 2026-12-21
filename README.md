# Live Quiz

İleri Programlama dersi kapsamında geliştirilen, yapay zekâ destekli canlı quiz uygulaması (Kahoot benzeri).

**Projenin Amacı:**
- Öğretmenlerin/kullanıcıların quiz ve sorular hazırlayabilmesi
- Canlı oturumlar (session) başlatıp öğrencilerin **kod** veya **QR kod** ile katılabilmesi
- İlerlemenin **manuel** (öğretmen kontrolünde) veya **zamanlı** (otomatik sayaç) olması
- Puanlamanın **statik** (sabit puan) veya **hıza bağlı** (hızlı cevaplayana daha çok puan) seçilebilmesi
- Belge yükleyip yapay zekâ (AI) ile otomatik soru üretilebilmesi
- Klasik (açık uçlu) soruların yapay zekâ tarafından otomatik kontrol edilip puanlanması
- Quiz sonunda soru istatistikleri ve katılımcı sıralaması (liderlik tablosu) gösterilmesi

---

## Proje Klasör Düzeni

```text
live_quiz/
├── backend/
│   ├── live_quiz.sln          # Çözüm (Solution) dosyası
│   ├── api/                   # Web API projesi (Backend kodları burada)
│   │   ├── Common/            # Herkesin kullanacağı ortak sınıflar (TemelEntity)
│   │   ├── Data/              # Veritabanı bağlantısı (AppDbContext)
│   │   ├── Features/          # TÜM ÖZELLİKLER BURADA (Herkes kendi klasöründe çalışır)
│   │   │   └── Kullanici/     # Örnek ve çalışan kullanıcı kayıt özelliği
│   │   └── Migrations/        # Veritabanı şema geçmişi
│   └── tests/                 # Birim testler (api ile birebir aynı klasör yapısında)
│
├── frontend/                  # React + TypeScript + Tailwind (Kullanıcı arayüzü)
│   └── src/
│       ├── app/               # Sayfa yönlendirmeleri (Router)
│       ├── shared/            # Ortak kodlar (API istemcisi vb.)
│       └── features/          # Ekranlar (Örn: features/kullanici/KayitSayfasi.tsx)
│
├── docs/                      # Görev rehberleri ve mimari dokümanlar
├── docker-compose.yml         # PostgreSQL veritabanı kurulumu
└── CONTRIBUTING.md            # Git kuralları ve adım adım görev yapma rehberi
```

---

## İlk Kurulum (Adım Adım Çalıştırma)

### Gereksinimler
1. **.NET SDK 9** yüklü olmalı ([İndir](https://dotnet.microsoft.com/download/dotnet/9.0))
2. **Node.js (v20 veya üzeri)** yüklü olmalı ([İndir](https://nodejs.org/))
3. **Docker Desktop** (açık ve çalışır durumda olmalı)
4. Terminalde `dotnet-ef` aracı kurulu olmalı:
   ```powershell
   dotnet tool install --global dotnet-ef
   ```

### 1. Veritabanını Başlatın
Terminali proje kök dizininde (`live_quiz`) açın:
```powershell
docker compose up -d
```
*(PostgreSQL arka planda `5432` portunda çalışacaktır).*

### 2. Veritabanı Tablolarını Oluşturun
```powershell
dotnet ef database update --project backend/api
```

### 3. Backend (API)'yi Çalıştırın
```powershell
dotnet run --project backend/api --launch-profile http
```
Tarayıcınızda açın: **[http://localhost:5249/swagger](http://localhost:5249/swagger)** (API arayüzünü göreceksiniz).

### 4. Frontend (Arayüz)'ü Çalıştırın
Yeni bir terminal açın ve şu komutları girin:
```powershell
cd frontend
npm install
npm run dev
```
Tarayıcınızda açın: **[http://localhost:5173/kayit](http://localhost:5173/kayit)** (Kayıt olma ekranı hazır çalışır durumdadır).

### 5. Testleri Çalıştırın
```powershell
dotnet test backend/live_quiz.sln
```
*(Tüm testlerin yeşil geçtiğini görmelisiniz).*

---

### 6. (İsteğe bağlı) E-posta ve Yapay Zeka Asistanı

- **E-posta (şifre sıfırlama kodu):** Geliştirmede `docker compose up -d mailpit` yeterli; gelen mailler http://localhost:8025 adresinde görünür. Gerçek gönderim için `backend/api/appsettings.Local.json` dosyasına `"Eposta"` ayarlarını (SMTP sunucusu, port, kullanıcı, uygulama şifresi) yazın.
- **Yapay Zeka Asistanı (sağdaki 🤖 Asistan paneli):** Notları özetler ve özetten çoktan seçmeli soru üretir (Claude, `claude-opus-5-5`). En kolay yol: sitede sağdaki **🤖 Asistan** panelini açıp anahtarı oradaki alana yapıştırmak; backend anahtarı Anthropic ile doğrulayıp `appsettings.Local.json` dosyasına kendisi kaydeder. Elle eklemek isterseniz [Anthropic Console](https://console.anthropic.com/settings/keys) üzerinden bir API anahtarı alıp `backend/api/appsettings.Local.json` dosyasına ekleyip kaydedin (backend'i yeniden başlatmak gerekmez; paneldeki "Tekrar kontrol et" düğmesine basmanız yeterli):

  ```json
  { "Asistan": { "ApiKey": "sk-ant-..." } }
  ```

  Alternatif olarak `ANTHROPIC_API_KEY` ortam değişkeni de kullanılabilir. `appsettings.Local.json` git'e eklenmez; anahtarı asla `appsettings.json` dosyasına yazmayın.

### 7. Telefonla Aynı Wi-Fi Üzerinden Katılma

1. Bilgisayar ve telefon aynı Wi-Fi'da olsun. Bilgisayarın adresini öğrenin: `ipconfig` → **IPv4 Address** (örn. `192.168.1.42`).
2. Backend'i ağa açık başlatın:
   ```powershell
   dotnet run --project backend/api --launch-profile ag
   ```
   (`--urls "http://0.0.0.0:5249"` ile aynı. Geliştirmede CORS, `192.168.x.x`, `10.x.x.x` ve `172.16-31.x.x` adreslerine kendiliğinden izin verir.)
3. Siteyi ağa açık başlatın:
   ```powershell
   npm --prefix frontend run dev:ag
   ```
4. Bilgisayarın tarayıcısında `localhost` yerine **`http://<PC-IP>:5173`** adresini açın. Lobideki QR kod artık `http://<PC-IP>:5173/katil?kod=...` olur; telefonla okutup katılabilirsiniz. Site, backend'e de aynı IP ile bağlanır (`.env` değiştirmeye gerek yok).
5. Telefon bağlanamazsa: Windows Güvenlik Duvarı'nda `dotnet` ve `node` için **özel ağ** izni verin (ilk çalıştırmada çıkan pencerede "İzin ver"). Bazı okul/kafe ağları cihazların birbirini görmesini engeller; o durumda telefonun hotspot'una bilgisayarı bağlayıp aynı adımları tekrarlayın.

## Önemli Dokümanlar ve Başlangıç Kılavuzları
- 📌 **Bireysel Çalışma & GitHub Şablon Rehberi:** -> **[CONTRIBUTING.md](CONTRIBUTING.md)**
- 📌 **1. Hafta Görevi (Son Teslim: 1 Aralık Salı):** -> **[docs/hafta1-bireysel-login-register.md](docs/hafta1-bireysel-login-register.md)**
- 📌 **2. Hafta Görevi (Son Teslim: 8 Aralık Salı):** -> **[docs/hafta2-bireysel-quiz-soru.md](docs/hafta2-bireysel-quiz-soru.md)**
- 📌 **Proje Mimarisi ve Katmanlar:** -> **[docs/mimari.md](docs/mimari.md)**
- 📌 **Genel CRUD Şablon Rehberi:** -> **[docs/hafta1/GOREV_SABLONU.md](docs/hafta1/GOREV_SABLONU.md)**
