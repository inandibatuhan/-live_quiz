using System.Security.Cryptography;
using System.Text;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;

namespace live_quiz.Features.Kullanici;

/// <summary>Is kurallari burada: e-posta tekrar kontrolu, sifre hashleme.</summary>
public class KullaniciServis(
    IKullaniciRepository repository,
    IPasswordHasher<KullaniciGirisi> sifreHasher) : IKullaniciServis
{
    public async Task<KayitSonucu> KaydetAsync(KayitDto dto)
    {
        // E-posta buyuk/kucuk harf farki olmadan tek tutulur
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await repository.EmailVarMiAsync(email))
            return KayitSonucu.EmailKayitli();

        var kullanici = new KullaniciGirisi
        {
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Email = email
        };
        kullanici.SifreHash = sifreHasher.HashPassword(kullanici, dto.Sifre);

        await repository.EkleAsync(kullanici);
        return KayitSonucu.Tamam(kullanici.Id);
    }

    public async Task<GirisSonucu> GirisYapAsync(GirisDto dto)
    {
        // Kayitta e-posta kucuk harfe cevrildigi icin burada da ayni normalizasyon yapilir
        var email = dto.Email.Trim().ToLowerInvariant();
        var kullanici = await repository.EmailIleGetirAsync(email);

        if (kullanici == null)
            return GirisSonucu.Basarisiz();

        // Girilen sifre, veritabanindaki hash ile PasswordHasher uzerinden karsilastirilir
        var dogrulama = sifreHasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, dto.Sifre);
        if (dogrulama == PasswordVerificationResult.Failed)
            return GirisSonucu.Basarisiz();

        return GirisSonucu.Tamam(kullanici.Id, $"{kullanici.Ad} {kullanici.Soyad}");
    }

    // ---------------- SIFREMI UNUTTUM / SIFRE YENILE ----------------

    public static readonly TimeSpan SifirlamaSuresi = TimeSpan.FromMinutes(30);

    /// <summary>Hesap var mi yok mu belli olmasin diye her durumda ayni mesaj doner.</summary>
    public const string SifirlamaMesaji =
        "Bu e-posta kayıtlıysa şifre yenileme bağlantısı gönderildi.";

    public async Task<SifremiUnuttumSonucu> SifremiUnuttumAsync(SifremiUnuttumDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var kullanici = await repository.EmailIleGetirAsync(email);
        if (kullanici == null)
            return new SifremiUnuttumSonucu(SifirlamaMesaji, null);

        // Tahmin edilemeyen, URL'de guvenle tasinabilen rastgele token
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

        await repository.SifirlamaEkleAsync(new SifreSifirlama
        {
            KullaniciId = kullanici.Id,
            TokenHash = TokenHash(token),
            BitisTarihi = DateTime.UtcNow.Add(SifirlamaSuresi)
        });

        return new SifremiUnuttumSonucu(SifirlamaMesaji, token);
    }

    public async Task<SifreYenileSonucu> SifreYenileAsync(SifreYenileDto dto)
    {
        var sifirlama = await repository.SifirlamaGetirAsync(TokenHash(dto.Token.Trim()));
        if (sifirlama == null || sifirlama.KullanilmaTarihi != null || sifirlama.BitisTarihi < DateTime.UtcNow)
            return new SifreYenileSonucu(false, "Bağlantı geçersiz veya süresi dolmuş. Lütfen yeniden talep edin.");

        var kullanici = await repository.IdIleGetirAsync(sifirlama.KullaniciId);
        if (kullanici == null)
            return new SifreYenileSonucu(false, "Bağlantı geçersiz veya süresi dolmuş. Lütfen yeniden talep edin.");

        kullanici.SifreHash = sifreHasher.HashPassword(kullanici, dto.YeniSifre);
        kullanici.GuncellenmeTarihi = DateTime.UtcNow;
        sifirlama.KullanilmaTarihi = DateTime.UtcNow; // tek kullanimlik

        await repository.KaydetAsync();
        return new SifreYenileSonucu(true, "Şifren güncellendi. Yeni şifrenle giriş yapabilirsin.");
    }

    public static string TokenHash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
