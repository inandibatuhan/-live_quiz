using live_quiz.Features.Kullanici;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace live_quiz.Tests.Features.Kullanici;

/// <summary>
/// ORNEK BIRIM TEST: Yeni bir servis yazdiginizda ayni deseni kullanin.
///  - Repository gercek veritabani yerine Moq ile taklit edilir (DB gerekmez).
///  - Her test tek bir davranisi dogrular.
///  - Isimlendirme: Metot_Durum_BeklenenSonuc
/// </summary>
public class KullaniciServisTests
{
    private readonly Mock<IKullaniciRepository> _repo = new();
    private readonly PasswordHasher<KullaniciGirisi> _hasher = new();
    private readonly KullaniciServis _servis;

    public KullaniciServisTests()
    {
        _servis = new KullaniciServis(_repo.Object, _hasher, new Mock<live_quiz.Common.Eposta.IEpostaServis>().Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<KullaniciServis>.Instance);
    }

    private static KayitDto GecerliDto() => new()
    {
        Ad = "Ayse",
        Soyad = "Yilmaz",
        Email = "  Ayse@Okul.com ",
        Sifre = "gizli123"
    };

    [Fact]
    public async Task Kaydet_YeniEmail_SifreyiHashleyipKaydeder()
    {
        // Arrange
        KullaniciGirisi? kaydedilen = null;
        _repo.Setup(r => r.EmailVarMiAsync(It.IsAny<string>())).ReturnsAsync(false);
        _repo.Setup(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()))
             .Callback<KullaniciGirisi>(k => kaydedilen = k)
             .Returns(Task.CompletedTask);

        // Act
        var sonuc = await _servis.KaydetAsync(GecerliDto());

        // Assert
        Assert.True(sonuc.Basarili);
        Assert.NotNull(sonuc.KullaniciId);
        Assert.NotNull(kaydedilen);
        Assert.Equal("ayse@okul.com", kaydedilen!.Email);          // kucuk harf + trim
        Assert.NotEqual("gizli123", kaydedilen.SifreHash);          // duz sifre saklanmaz
        Assert.Equal(PasswordVerificationResult.Success,
            _hasher.VerifyHashedPassword(kaydedilen, kaydedilen.SifreHash, "gizli123"));
        _repo.Verify(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()), Times.Once);
    }

    [Fact]
    public async Task Kaydet_KayitliEmail_HataDonerVeKaydetmez()
    {
        // Arrange
        _repo.Setup(r => r.EmailVarMiAsync("ayse@okul.com")).ReturnsAsync(true);

        // Act
        var sonuc = await _servis.KaydetAsync(GecerliDto());

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.KullaniciId);
        _repo.Verify(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()), Times.Never);
    }

    // ---------------- GIRIS (LOGIN) TESTLERI ----------------

    /// <summary>Veritabaninda kayitli gibi davranacak, sifresi "gizli123" olan kullanici.</summary>
    private KullaniciGirisi KayitliKullanici()
    {
        var kullanici = new KullaniciGirisi { Ad = "Ayse", Soyad = "Yilmaz", Email = "ayse@okul.com" };
        kullanici.SifreHash = _hasher.HashPassword(kullanici, "gizli123");
        return kullanici;
    }

    [Fact]
    public async Task GirisYap_DogruSifre_BasariliVeAdSoyadDoner()
    {
        // Arrange
        var kullanici = KayitliKullanici();
        _repo.Setup(r => r.EmailIleGetirAsync("ayse@okul.com")).ReturnsAsync(kullanici);

        // Act: e-posta bosluklu ve buyuk harfli girilse de bulunmali
        var sonuc = await _servis.GirisYapAsync(new GirisDto { Email = "  Ayse@Okul.com ", Sifre = "gizli123" });

        // Assert
        Assert.True(sonuc.Basarili);
        Assert.Equal(kullanici.Id, sonuc.KullaniciId);
        Assert.Equal("Ayse Yilmaz", sonuc.AdSoyad);
    }

    [Fact]
    public async Task GirisYap_YanlisSifre_BasarisizDoner()
    {
        // Arrange
        _repo.Setup(r => r.EmailIleGetirAsync("ayse@okul.com")).ReturnsAsync(KayitliKullanici());

        // Act
        var sonuc = await _servis.GirisYapAsync(new GirisDto { Email = "ayse@okul.com", Sifre = "yanlis99" });

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.KullaniciId);
        Assert.Null(sonuc.AdSoyad);
    }

    [Fact]
    public async Task GirisYap_KayitsizEmail_BasarisizDoner()
    {
        // Arrange
        _repo.Setup(r => r.EmailIleGetirAsync(It.IsAny<string>())).ReturnsAsync((KullaniciGirisi?)null);

        // Act
        var sonuc = await _servis.GirisYapAsync(new GirisDto { Email = "yok@okul.com", Sifre = "gizli123" });

        // Assert: yanlis sifreyle ayni mesaj (hangi e-postalarin kayitli oldugu anlasilmasin)
        Assert.False(sonuc.Basarili);
        Assert.Equal(GirisSonucu.Basarisiz().Mesaj, sonuc.Mesaj);
    }
}
