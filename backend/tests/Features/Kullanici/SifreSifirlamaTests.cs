using live_quiz.Common.Eposta;
using live_quiz.Features.Kullanici;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace live_quiz.Tests.Features.Kullanici;

public class SifreSifirlamaTests
{
    private readonly Mock<IKullaniciRepository> _repo = new();
    private readonly Mock<IEpostaServis> _eposta = new();
    private readonly PasswordHasher<KullaniciGirisi> _hasher = new();
    private readonly KullaniciServis _servis;
    private readonly KullaniciGirisi _kullanici = new() { Ad = "Ayse", Soyad = "B", Email = "a@b.com" };

    public SifreSifirlamaTests()
    {
        _servis = new KullaniciServis(_repo.Object, _hasher, _eposta.Object, NullLogger<KullaniciServis>.Instance);
        _kullanici.SifreHash = _hasher.HashPassword(_kullanici, "eskiSifre");
        _repo.Setup(r => r.EmailIleGetirAsync("a@b.com")).ReturnsAsync(_kullanici);
    }

    private SifreSifirlama SonKod(string kod, DateTime bitis, DateTime? olusturulma = null)
    {
        var s = new SifreSifirlama
        {
            KullaniciId = _kullanici.Id,
            KodHash = KullaniciServis.KodHash(_kullanici.Id, kod),
            BitisTarihi = bitis,
            OlusturulmaTarihi = olusturulma ?? DateTime.UtcNow.AddMinutes(-5)
        };
        _repo.Setup(r => r.SonSifirlamaGetirAsync(_kullanici.Id)).ReturnsAsync(s);
        return s;
    }

    private static SifreYenileDto Yenile(string kod) => new() { Email = "a@b.com", Kod = kod, YeniSifre = "yeniSifre" };

    [Fact]
    public async Task SifremiUnuttum_KayitliEmail_AltiHaneliKodEpostaylaGider_SadeceHashSaklanir()
    {
        SifreSifirlama? kayit = null;
        string? konu = null, metin = null;
        _repo.Setup(r => r.SifirlamaEkleAsync(It.IsAny<SifreSifirlama>()))
             .Callback<SifreSifirlama>(s => kayit = s).Returns(Task.CompletedTask);
        _eposta.Setup(e => e.GonderAsync("a@b.com", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
               .Callback<string, string, string, string, string>((_, _, k, _, m) => { konu = k; metin = m; })
               .Returns(Task.CompletedTask);

        var sonuc = await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = " A@B.com " });

        Assert.Equal(KullaniciServis.SifirlamaMesaji, sonuc.Mesaj);
        var kod = konu![^6..];
        Assert.Matches(@"^\d{6}$", kod);
        Assert.Contains(kod, metin);
        Assert.Equal(KullaniciServis.KodHash(_kullanici.Id, kod), kayit!.KodHash); // kodun kendisi saklanmaz
        Assert.DoesNotContain(kod, kayit.KodHash);
        Assert.InRange(kayit.BitisTarihi, DateTime.UtcNow.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
    }

    [Fact]
    public async Task SifremiUnuttum_KayitsizEmail_AyniMesaj_EpostaGitmez()
    {
        var sonuc = await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = "yok@b.com" });

        Assert.Equal(KullaniciServis.SifirlamaMesaji, sonuc.Mesaj);
        _eposta.VerifyNoOtherCalls();
        _repo.Verify(r => r.SifirlamaEkleAsync(It.IsAny<SifreSifirlama>()), Times.Never);
    }

    [Fact]
    public async Task SifremiUnuttum_BirDakikaIcindeTekrar_YeniKodGondermez()
    {
        SonKod("111111", DateTime.UtcNow.AddMinutes(14), olusturulma: DateTime.UtcNow.AddSeconds(-20));

        await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = "a@b.com" });

        _eposta.VerifyNoOtherCalls();
        _repo.Verify(r => r.SifirlamaEkleAsync(It.IsAny<SifreSifirlama>()), Times.Never);
    }

    [Fact]
    public async Task SifremiUnuttum_EpostaHatasi_KullaniciyaYansimaz()
    {
        _eposta.Setup(e => e.GonderAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
               .ThrowsAsync(new InvalidOperationException("SMTP kapali"));

        var sonuc = await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = "a@b.com" });

        Assert.Equal(KullaniciServis.SifirlamaMesaji, sonuc.Mesaj);
    }

    [Fact]
    public async Task SifreYenile_DogruKod_SifreDegisir_KodKullanilmisOlur()
    {
        var s = SonKod("123456", DateTime.UtcNow.AddMinutes(10));

        var sonuc = await _servis.SifreYenileAsync(Yenile(" 123456 "));

        Assert.True(sonuc.Basarili);
        Assert.NotNull(s.KullanilmaTarihi);
        Assert.NotEqual(PasswordVerificationResult.Failed,
            _hasher.VerifyHashedPassword(_kullanici, _kullanici.SifreHash, "yeniSifre"));
    }

    [Fact]
    public async Task SifreYenile_YanlisKod_DenemeSayar_BesteKilitlenir()
    {
        var s = SonKod("123456", DateTime.UtcNow.AddMinutes(10));

        for (var i = 1; i <= KullaniciServis.EnFazlaHataliDeneme; i++)
            Assert.False((await _servis.SifreYenileAsync(Yenile("000000"))).Basarili);

        Assert.Equal(KullaniciServis.EnFazlaHataliDeneme, s.HataliDeneme);
        // Kilitlendikten sonra dogru kod da kabul edilmez
        var son = await _servis.SifreYenileAsync(Yenile("123456"));
        Assert.False(son.Basarili);
        Assert.Contains("Yeni kod", son.Mesaj);
        Assert.Null(s.KullanilmaTarihi);
    }

    [Fact]
    public async Task SifreYenile_SuresiDolmus_KullanilmisVeyaKodYok_Reddedilir()
    {
        SonKod("123456", DateTime.UtcNow.AddMinutes(-1));
        Assert.False((await _servis.SifreYenileAsync(Yenile("123456"))).Basarili);

        var kullanilmis = SonKod("123456", DateTime.UtcNow.AddMinutes(10));
        kullanilmis.KullanilmaTarihi = DateTime.UtcNow;
        Assert.False((await _servis.SifreYenileAsync(Yenile("123456"))).Basarili);

        _repo.Setup(r => r.SonSifirlamaGetirAsync(_kullanici.Id)).ReturnsAsync((SifreSifirlama?)null);
        Assert.False((await _servis.SifreYenileAsync(Yenile("123456"))).Basarili);
    }

    [Fact]
    public void KodHash_AyniKodFarkliKullanicida_FarkliHash()
        => Assert.NotEqual(KullaniciServis.KodHash(Guid.NewGuid(), "123456"), KullaniciServis.KodHash(Guid.NewGuid(), "123456"));
}
