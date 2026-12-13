using live_quiz.Features.Kullanici;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace live_quiz.Tests.Features.Kullanici;

public class SifreSifirlamaTests
{
    private readonly Mock<IKullaniciRepository> _repo = new();
    private readonly PasswordHasher<KullaniciGirisi> _hasher = new();
    private readonly KullaniciServis _servis;
    private readonly KullaniciGirisi _kullanici = new() { Ad = "A", Soyad = "B", Email = "a@b.com" };

    public SifreSifirlamaTests()
    {
        _servis = new KullaniciServis(_repo.Object, _hasher);
        _kullanici.SifreHash = _hasher.HashPassword(_kullanici, "eskiSifre");
        _repo.Setup(r => r.EmailIleGetirAsync("a@b.com")).ReturnsAsync(_kullanici);
        _repo.Setup(r => r.IdIleGetirAsync(_kullanici.Id)).ReturnsAsync(_kullanici);
    }

    [Fact]
    public async Task SifremiUnuttum_KayitsizEmail_AyniMesajTokenYok()
    {
        var sonuc = await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = "yok@b.com" });

        Assert.Equal(KullaniciServis.SifirlamaMesaji, sonuc.Mesaj); // hesap var mi belli olmaz
        Assert.Null(sonuc.Token);
        _repo.Verify(r => r.SifirlamaEkleAsync(It.IsAny<SifreSifirlama>()), Times.Never);
    }

    [Fact]
    public async Task SifremiUnuttum_KayitliEmail_TokeninSadeceHashiSaklanir()
    {
        SifreSifirlama? kayit = null;
        _repo.Setup(r => r.SifirlamaEkleAsync(It.IsAny<SifreSifirlama>()))
             .Callback<SifreSifirlama>(s => kayit = s).Returns(Task.CompletedTask);

        var sonuc = await _servis.SifremiUnuttumAsync(new SifremiUnuttumDto { Email = " A@B.com " });

        Assert.NotNull(sonuc.Token);
        Assert.NotEqual(sonuc.Token, kayit!.TokenHash);
        Assert.Equal(KullaniciServis.TokenHash(sonuc.Token!), kayit.TokenHash);
        Assert.True(kayit.BitisTarihi > DateTime.UtcNow);
    }

    [Fact]
    public async Task SifreYenile_GecerliToken_SifreDegisirVeTokenKullanilmisOlur()
    {
        var sifirlama = Sifirlama("tok", DateTime.UtcNow.AddMinutes(10));

        var sonuc = await _servis.SifreYenileAsync(new SifreYenileDto { Token = "tok", YeniSifre = "yeniSifre" });

        Assert.True(sonuc.Basarili);
        Assert.NotNull(sifirlama.KullanilmaTarihi);
        Assert.NotEqual(PasswordVerificationResult.Failed,
            _hasher.VerifyHashedPassword(_kullanici, _kullanici.SifreHash, "yeniSifre"));
        _repo.Verify(r => r.KaydetAsync(), Times.Once);
    }

    [Fact]
    public async Task SifreYenile_SuresiDolmusVeyaKullanilmis_Reddedilir()
    {
        Sifirlama("eski", DateTime.UtcNow.AddMinutes(-1));
        var kullanilmis = Sifirlama("kul", DateTime.UtcNow.AddMinutes(10));
        kullanilmis.KullanilmaTarihi = DateTime.UtcNow;

        Assert.False((await _servis.SifreYenileAsync(new SifreYenileDto { Token = "eski", YeniSifre = "yeniSifre" })).Basarili);
        Assert.False((await _servis.SifreYenileAsync(new SifreYenileDto { Token = "kul", YeniSifre = "yeniSifre" })).Basarili);
        Assert.False((await _servis.SifreYenileAsync(new SifreYenileDto { Token = "hic", YeniSifre = "yeniSifre" })).Basarili);
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    private SifreSifirlama Sifirlama(string token, DateTime bitis)
    {
        var s = new SifreSifirlama { KullaniciId = _kullanici.Id, TokenHash = KullaniciServis.TokenHash(token), BitisTarihi = bitis };
        _repo.Setup(r => r.SifirlamaGetirAsync(s.TokenHash)).ReturnsAsync(s);
        return s;
    }
}
