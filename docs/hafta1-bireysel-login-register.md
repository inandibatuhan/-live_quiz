# 1. Hafta Bireysel Görevi: Giriş ve Kayıt (Login & Register) Akışı

**Son Teslim & Canlı Kontrol Tarihi:** 1 Aralık Salı (Ders Saati)  
**Değerlendirme:** Bire bir 3-4 dakikalık kod açıklaması ve canlı kod müdahalesi (mutation test).

---

## 🎯 Görevin Amacı ve Kapsamı
Mevcut projemizde **Kullanıcı Kaydı (Register)** altyapısı çalışır durumdadır. Bu haftaki göreviniz:
1. Kayıtlı kullanıcıların sisteme **e-posta ve şifre** ile giriş yapabilmesini sağlayan **Giriş (Login)** altyapısını hem Backend hem Frontend tarafında geliştirmek.
2. Kayıt olma ve Giriş yapma sayfaları arasında geçişleri sağlamak.
3. Kullanıcı giriş yaptığında kullanıcı adını ekranda/navbar'da göstermek.

---

## 🛠️ Adım Adım Yapılacaklar Rehberi

### BÖLÜM 1: BACKEND GELİŞTİRMESİ (`backend/api/Features/Kullanici/`)

Mevcut `Kullanici` klasöründeki dosyaları genişleteceksiniz:

#### 1. DTO'ları Oluşturun
- `Dtos/GirisDto.cs`:
  ```csharp
  using System.ComponentModel.DataAnnotations;

  namespace live_quiz.Features.Kullanici.Dtos;

  public class GirisDto
  {
      [Required(ErrorMessage = "E-posta zorunludur.")]
      [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
      public string Email { get; set; } = string.Empty;

      [Required(ErrorMessage = "Şifre zorunludur.")]
      public string Sifre { get; set; } = string.Empty;
  }
  ```
- `Dtos/GirisSonucu.cs`:
  ```csharp
  namespace live_quiz.Features.Kullanici.Dtos;

  public record GirisSonucu(bool Basarili, string Mesaj, Guid? KullaniciId = null, string? AdSoyad = null)
  {
      public static GirisSonucu Tamam(Guid id, string adSoyad) 
          => new(true, "Giriş başarılı", id, adSoyad);

      public static GirisSonucu Basarisiz() 
          => new(false, "E-posta veya şifre hatalı");
  }
  ```

#### 2. Repository Katmanına Metot Ekleyin
- `IKullaniciRepository.cs` dosyasına ekleyin:
  ```csharp
  Task<KullaniciGirisi?> EmailIleGetirAsync(string email);
  ```
- `KullaniciRepository.cs` dosyasına uygulayın:
  ```csharp
  public Task<KullaniciGirisi?> EmailIleGetirAsync(string email)
  {
      return db.Set<KullaniciGirisi>().FirstOrDefaultAsync(k => k.Email == email);
  }
  ```

#### 3. Servis Katmanında Şifre Doğrulamasını Yapın
- `IKullaniciServis.cs` dosyasına ekleyin:
  ```csharp
  Task<GirisSonucu> GirisYapAsync(GirisDto dto);
  ```
- `KullaniciServis.cs` dosyasına uygulayın:
  ```csharp
  public async Task<GirisSonucu> GirisYapAsync(GirisDto dto)
  {
      var email = dto.Email.Trim().ToLowerInvariant();
      var kullanici = await repository.EmailIleGetirAsync(email);

      if (kullanici == null)
          return GirisSonucu.Basarisiz();

      // PasswordHasher ile veritabanındaki hash ile girilen şifreyi karşılaştırın
      var dogrulama = sifreHasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, dto.Sifre);
      if (dogrulama == PasswordVerificationResult.Failed)
          return GirisSonucu.Basarisiz();

      return GirisSonucu.Tamam(kullanici.Id, $"{kullanici.Ad} {kullanici.Soyad}");
  }
  ```

#### 4. Controller'a Login Endpoint'ini Ekleyin
- `KullaniciController.cs` dosyasına ekleyin:
  ```csharp
  [HttpPost("giris")]
  [ProducesResponseType(typeof(GirisSonucu), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(GirisSonucu), StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Giris([FromBody] GirisDto dto)
  {
      var sonuc = await servis.GirisYapAsync(dto);
      if (!sonuc.Basarili)
          return BadRequest(sonuc);

      return Ok(sonuc);
  }
  ```

#### 5. Birim Testlerini Yazın (`backend/tests/Features/Kullanici/KullaniciServisTests.cs`)
- En az 2 yeni test yazın:
  1. Doğru şifre girildiğinde başarılı sonuç ve AdSoyad dönüyor mu?
  2. Yanlış şifre veya kayıtlı olmayan e-posta girildiğinde başarısız dönüyor mu?
- Testleri çalıştırın: `dotnet test backend/live_quiz.sln`

---

### BÖLÜM 2: FRONTEND GELİŞTİRMESİ (`frontend/src/features/kullanici/`)

1. **`kullaniciApi.ts`**:
   `girisYap(istek: GirisIstegi)` fonksiyonunu ekleyin (`POST /api/kullanici/giris`).
2. **`GirisSayfasi.tsx`**:
   - E-posta ve şifre inputları.
   - "Giriş Yap" butonu.
   - Altında: *"Hesabınız yok mu? **Kayıt Olun**"* linki (`/kayit`).
3. **`KayitSayfasi.tsx`**:
   - Altına: *"Zaten hesabınız var mı? **Giriş Yapın**"* linki (`/giris`).
   - Kayıt başarılı olunca `navigate('/giris')` ile giriş sayfasına yönlendirme.
4. **Router (`app/router.tsx`)**:
   - `/giris` yolunu ekleyin.
5. **Navbar (`shared/ui/Navbar.tsx`)**:
   - Giriş yapıldığında dönen `AdSoyad` bilgisini `localStorage.setItem('kullanici', ...)` ile kaydedip Navbar'da *"Hoş geldin, [Ad Soyad]"* olarak gösterin ve bir "Çıkış Yap" butonu koyun.

---

## 🎓 3. Canlı Kontrol (Dersteki 3 Dakikalık Sınav) Hazırlığı

Ders saatinde hoca sizin ekranınızı açtırıp şu tarz canlı değişiklikler isteyecektir. Derse gelmeden önce bu senaryoları mutlaka kendi kendinize deneyin:

* **Soru 1:** *"Kullanıcı giriş yaptığında dönen sonuca kullanıcının e-posta adresini de ekle ve ekranda göster."*
* **Soru 2:** *"Kayıt olurken şifre en az 6 karakterdi, bunu 8 karakter yap ve içine '?' veya '!' gibi özel karakter girilmesini zorunlu tut."*
* **Soru 3:** *"Giriş sayfasında şifre alanının yanına şifreyi göster/gizle ikonu koy."*
* **Soru 4:** *"Kullanıcı adını büyük harflerle yazdır veya kayıt olurken ad ve soyadın baş harflerini otomatik büyüt."*
