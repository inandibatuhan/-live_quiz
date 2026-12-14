using live_quiz.Features.Canli;
using live_quiz.Features.Oturum;
using live_quiz.Features.Oturum.Dtos;
using live_quiz.Features.Quiz;
using Microsoft.EntityFrameworkCore;
using Moq;
// Namespace ile sinif ayni adi tasidigi icin entity'lere takma ad veriyoruz
using OturumEntity = live_quiz.Features.Oturum.Oturum;
using QuizEntity = live_quiz.Features.Quiz.Quiz;
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Oturum;

public class OturumServisTests
{
    private readonly Mock<IOturumRepository> _repo = new();
    private readonly Mock<IQuizRepository> _quizRepo = new();
    private readonly Mock<ICanliBildirim> _bildirim = new();
    private readonly OturumServis _servis;

    private readonly Guid _hostId = Guid.NewGuid();

    public OturumServisTests()
    {
        _servis = new OturumServis(_repo.Object, _quizRepo.Object, _bildirim.Object);
    }

    private QuizEntity QuizHazirla(int soruSayisi)
    {
        var quiz = new QuizEntity { KullaniciId = _hostId, Baslik = "Hafta 3" };
        for (var i = 0; i < soruSayisi; i++)
            quiz.Sorular.Add(new SoruEntity { QuizId = quiz.Id, Metin = $"Soru {i + 1}" });
        _quizRepo.Setup(r => r.SorularlaGetirAsync(quiz.Id)).ReturnsAsync(quiz);
        return quiz;
    }

    private OturumEntity LobiHazirla(params string[] takmaAdlar)
    {
        var oturum = new OturumEntity { KatilimKodu = "A7K9P2", Durum = OturumDurumu.Lobi };
        oturum.Katilimcilar.AddRange(takmaAdlar.Select(ad => new OturumKatilimcisi { OturumId = oturum.Id, TakmaAd = ad }));
        _repo.Setup(r => r.KodIleGetirAsync("A7K9P2")).ReturnsAsync(oturum);
        return oturum;
    }

    private OturumOlusturDto OlusturDto(Guid quizId) => new()
    {
        QuizId = quizId,
        HostKullaniciId = _hostId,
        PuanlamaTuru = PuanlamaTuru.HizaBagli,
        IlerlemeTuru = IlerlemeTuru.Zamanli
    };

    // ---------- Oturum olusturma ----------

    [Fact]
    public async Task Olustur_SorusuOlanQuiz_AltiKarakterliKodlaLobiAcar()
    {
        var quiz = QuizHazirla(soruSayisi: 2);
        OturumEntity? kaydedilen = null;
        _repo.Setup(r => r.EkleAsync(It.IsAny<OturumEntity>()))
            .Callback<OturumEntity>(o => kaydedilen = o)
            .Returns(Task.CompletedTask);

        var sonuc = await _servis.OlusturAsync(OlusturDto(quiz.Id));

        Assert.True(sonuc.Basarili);
        Assert.Matches("^[A-Z0-9]{6}$", sonuc.Oturum!.KatilimKodu);
        Assert.Equal("Hafta 3", sonuc.Oturum.QuizBasligi);
        Assert.NotNull(kaydedilen);
        Assert.Equal(OturumDurumu.Lobi, kaydedilen.Durum);
        Assert.Null(kaydedilen.AktifSoruSirasi);
        Assert.Equal(PuanlamaTuru.HizaBagli, kaydedilen.PuanlamaTuru);
        Assert.Equal(IlerlemeTuru.Zamanli, kaydedilen.IlerlemeTuru);
    }

    [Fact]
    public async Task Olustur_KodZatenVarsa_YenisiniUretir()
    {
        var quiz = QuizHazirla(soruSayisi: 1);
        _repo.SetupSequence(r => r.KatilimKoduVarMiAsync(It.IsAny<string>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        Assert.True((await _servis.OlusturAsync(OlusturDto(quiz.Id))).Basarili);

        _repo.Verify(r => r.KatilimKoduVarMiAsync(It.IsAny<string>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Olustur_SorusuOlmayanQuiz_HataDoner()
    {
        var quiz = QuizHazirla(soruSayisi: 0);

        var sonuc = await _servis.OlusturAsync(OlusturDto(quiz.Id));

        Assert.False(sonuc.Basarili);
        Assert.Equal(400, sonuc.HataKodu);
        _repo.Verify(r => r.EkleAsync(It.IsAny<OturumEntity>()), Times.Never);
    }

    [Fact]
    public async Task Olustur_QuizYokVeyaBaskasinin_404Doner()
    {
        var baskasinin = QuizHazirla(soruSayisi: 1);
        baskasinin.KullaniciId = Guid.NewGuid();

        Assert.Equal(404, (await _servis.OlusturAsync(OlusturDto(Guid.NewGuid()))).HataKodu);
        Assert.Equal(404, (await _servis.OlusturAsync(OlusturDto(baskasinin.Id))).HataKodu);
        _repo.Verify(r => r.EkleAsync(It.IsAny<OturumEntity>()), Times.Never);
    }

    // ---------- Oturuma katilma ----------

    [Fact]
    public async Task Katil_GecerliKodVeAd_MisafirOlarakEklerVeLobiyeHaberVerir()
    {
        var oturum = LobiHazirla("Ayse");
        OturumKatilimcisi? eklenen = null;
        _repo.Setup(r => r.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()))
            .Callback<OturumKatilimcisi>(k => eklenen = k)
            .Returns(Task.CompletedTask);

        // Kod bosluklu ve kucuk harfle girilse de bulunmali
        var sonuc = await _servis.KatilAsync(new OturumaKatilDto { KatilimKodu = " a7k9p2 ", TakmaAd = " Ali " });

        Assert.True(sonuc.Basarili);
        Assert.NotNull(eklenen);
        Assert.Equal("Ali", eklenen.TakmaAd);
        Assert.Equal(oturum.Id, eklenen.OturumId);
        Assert.True(eklenen.GeciciMi);
        Assert.Null(eklenen.KullaniciId);
        Assert.Equal(0, eklenen.ToplamPuan);
        _bildirim.Verify(b => b.YenileAsync(oturum.Id), Times.Once);
    }

    [Fact]
    public async Task Katil_GirisYapmisKullanici_GeciciDegildir()
    {
        LobiHazirla();
        var kullaniciId = Guid.NewGuid();
        _quizRepo.Setup(r => r.KullaniciVarMiAsync(kullaniciId)).ReturnsAsync(true);

        var sonuc = await _servis.KatilAsync(
            new OturumaKatilDto { KatilimKodu = "A7K9P2", TakmaAd = "Ali", KullaniciId = kullaniciId });

        Assert.False(sonuc.Katilim!.GeciciMi);
    }

    [Theory]
    [InlineData("Ali", "ALI")]
    [InlineData("Ali", "ali")]
    [InlineData("ALİ", "ali")]
    [InlineData("IŞIK", "ışık")]
    public async Task Katil_AyniTakmaAd_HarfDuyarsiz409Doner(string mevcut, string yeni)
    {
        LobiHazirla(mevcut);

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto { KatilimKodu = "A7K9P2", TakmaAd = yeni });

        Assert.Equal(409, sonuc.HataKodu);
        Assert.Equal("Bu takma ad bu oturumda kullanılıyor.", sonuc.Hata);
        _repo.Verify(r => r.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()), Times.Never);
    }

    [Fact]
    public async Task Katil_AyniAndaAyniAd_VeritabaniHatasini409Yapar()
    {
        LobiHazirla();
        _repo.Setup(r => r.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>())).ThrowsAsync(new DbUpdateException());

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto { KatilimKodu = "A7K9P2", TakmaAd = "Ali" });

        Assert.Equal(409, sonuc.HataKodu);
    }

    [Fact]
    public async Task Katil_YanlisKod_404Doner()
    {
        LobiHazirla();

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto { KatilimKodu = "YANLIS", TakmaAd = "Ali" });

        Assert.False(sonuc.Basarili);
        Assert.Equal(404, sonuc.HataKodu);
    }

    [Theory]
    [InlineData(OturumDurumu.SoruAktif)]
    [InlineData(OturumDurumu.Tamamlandi)]
    [InlineData(OturumDurumu.Iptal)]
    public async Task Katil_LobiDisinda_Reddedilir(OturumDurumu durum)
    {
        LobiHazirla().Durum = durum;

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto { KatilimKodu = "A7K9P2", TakmaAd = "Ali" });

        Assert.Equal(400, sonuc.HataKodu);
        _repo.Verify(r => r.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()), Times.Never);
    }
}
