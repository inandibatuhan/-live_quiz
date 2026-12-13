using System.Net;
using System.Security.Cryptography;
using System.Text;
using live_quiz.Common.Eposta;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;

namespace live_quiz.Features.Kullanici;

/// <summary>Is kurallari burada: e-posta tekrar kontrolu, sifre hashleme, sifre sifirlama kodu.</summary>
public class KullaniciServis(
    IKullaniciRepository repository,
    IPasswordHasher<KullaniciGirisi> sifreHasher,
    IEpostaServis eposta,
    ILogger<KullaniciServis> log) : IKullaniciServis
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

    // ---------------- SIFREMI UNUTTUM (e-postayla 6 haneli kod) ----------------

    public static readonly TimeSpan KodSuresi = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan YenidenGondermeBeklemesi = TimeSpan.FromSeconds(60);
    public const int EnFazlaHataliDeneme = 5;

    /// <summary>Hesap var mi yok mu belli olmasin diye her durumda ayni mesaj doner.</summary>
    public const string SifirlamaMesaji =
        "Bu e-posta kayıtlıysa 6 haneli sıfırlama kodu gönderildi. Gelen kutunu (ve spam klasörünü) kontrol et.";

    private const string GecersizKodMesaji = "Kod geçersiz veya süresi dolmuş. Yeni kod iste.";

    public async Task<SifremiUnuttumSonucu> SifremiUnuttumAsync(SifremiUnuttumDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var kullanici = await repository.EmailIleGetirAsync(email);
        if (kullanici == null)
            return new SifremiUnuttumSonucu(SifirlamaMesaji);

        // Ust uste tiklamalarla kutuyu doldurmayi engelle (dakikada en fazla 1 kod)
        var son = await repository.SonSifirlamaGetirAsync(kullanici.Id);
        if (son != null && son.KullanilmaTarihi == null
            && DateTime.UtcNow - son.OlusturulmaTarihi < YenidenGondermeBeklemesi)
            return new SifremiUnuttumSonucu(SifirlamaMesaji);

        var kod = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        // Yeni kod eskisini gecersiz kilar: dogrulamada sadece en son kayit kullanilir
        await repository.SifirlamaEkleAsync(new SifreSifirlama
        {
            KullaniciId = kullanici.Id,
            KodHash = KodHash(kullanici.Id, kod),
            BitisTarihi = DateTime.UtcNow.Add(KodSuresi)
        });

        try
        {
            await eposta.GonderAsync(
                kullanici.Email,
                $"{kullanici.Ad} {kullanici.Soyad}",
                $"Live Quiz şifre sıfırlama kodun: {kod}",
                KodEpostasiHtml(kullanici.Ad, kod),
                $"Merhaba {kullanici.Ad},\n\nŞifre sıfırlama kodun: {kod}\n\n" +
                $"Kod {KodSuresi.TotalMinutes:0} dakika geçerlidir. Bu isteği sen yapmadıysan bu e-postayı yok sayabilirsin.");
            log.LogInformation("Sifre sifirlama kodu e-postayla gonderildi: {Email}", kullanici.Email);
        }
        catch (Exception ex)
        {
            // Kullaniciya hata gosterilmez (hesap var mi belli olmasin); sorun loga yazilir
            log.LogError(ex, "Sifre sifirlama e-postasi gonderilemedi: {Email}", kullanici.Email);
        }

        return new SifremiUnuttumSonucu(SifirlamaMesaji);
    }

    public async Task<SifreYenileSonucu> SifreYenileAsync(SifreYenileDto dto)
    {
        var kullanici = await repository.EmailIleGetirAsync(dto.Email.Trim().ToLowerInvariant());
        if (kullanici == null)
            return new SifreYenileSonucu(false, GecersizKodMesaji);

        var sifirlama = await repository.SonSifirlamaGetirAsync(kullanici.Id);
        if (sifirlama == null || sifirlama.KullanilmaTarihi != null || sifirlama.BitisTarihi < DateTime.UtcNow)
            return new SifreYenileSonucu(false, GecersizKodMesaji);

        if (sifirlama.HataliDeneme >= EnFazlaHataliDeneme)
            return new SifreYenileSonucu(false, "Çok fazla hatalı deneme yapıldı. Yeni kod iste.");

        var beklenen = Convert.FromHexString(sifirlama.KodHash);
        var girilen = Convert.FromHexString(KodHash(kullanici.Id, dto.Kod.Trim()));
        if (!CryptographicOperations.FixedTimeEquals(beklenen, girilen))
        {
            sifirlama.HataliDeneme++;
            await repository.KaydetAsync();
            var kalan = EnFazlaHataliDeneme - sifirlama.HataliDeneme;
            return new SifreYenileSonucu(false, kalan > 0
                ? $"Kod hatalı. {kalan} deneme hakkın kaldı."
                : "Çok fazla hatalı deneme yapıldı. Yeni kod iste.");
        }

        kullanici.SifreHash = sifreHasher.HashPassword(kullanici, dto.YeniSifre);
        kullanici.GuncellenmeTarihi = DateTime.UtcNow;
        sifirlama.KullanilmaTarihi = DateTime.UtcNow; // tek kullanimlik

        await repository.KaydetAsync();
        return new SifreYenileSonucu(true, "Şifren güncellendi. Yeni şifrenle giriş yapabilirsin.");
    }

    /// <summary>Kod kullanici Id'si ile birlikte hash'lenir: ayni kod farkli kullanicilarda farkli hash verir.</summary>
    public static string KodHash(Guid kullaniciId, string kod)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{kullaniciId:N}:{kod}")));

    private static string KodEpostasiHtml(string ad, string kod)
    {
        var guvenliAd = WebUtility.HtmlEncode(ad);
        var kutular = string.Concat(kod.Select(c =>
            $"<span style=\"display:inline-block;width:42px;height:52px;line-height:52px;margin:0 3px;" +
            $"border-radius:10px;background:#f5f3ff;border:2px solid #c4b5fd;font-size:28px;font-weight:800;color:#6d28d9\">{c}</span>"));
        return $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;background:#faf5ff;padding:32px">
              <div style="max-width:480px;margin:auto;background:#fff;border-radius:20px;overflow:hidden;box-shadow:0 8px 24px rgba(124,58,237,.15)">
                <div style="background:linear-gradient(90deg,#7c3aed,#d946ef,#fbbf24);padding:24px;text-align:center;color:#fff">
                  <div style="font-size:36px">⚡</div>
                  <div style="font-size:22px;font-weight:800">Live Quiz</div>
                </div>
                <div style="padding:28px;text-align:center;color:#334155">
                  <p style="font-size:16px;margin:0 0 8px">Merhaba <b>{guvenliAd}</b>,</p>
                  <p style="margin:0 0 20px">Şifreni sıfırlamak için aşağıdaki kodu kullan:</p>
                  <div style="margin:0 0 20px">{kutular}</div>
                  <p style="font-size:13px;color:#64748b;margin:0">Kod <b>{KodSuresi.TotalMinutes:0} dakika</b> geçerlidir ve tek kullanımlıktır.</p>
                  <p style="font-size:13px;color:#64748b;margin:8px 0 0">Bu isteği sen yapmadıysan bu e-postayı yok sayabilirsin; şifren değişmez.</p>
                </div>
              </div>
            </div>
            """;
    }
}
