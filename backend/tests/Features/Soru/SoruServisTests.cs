using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
using live_quiz.Features.Soru.Dtos;
using Moq;
// "Soru" hem namespace hem sinif adi oldugu icin entity'ye takma ad veriyoruz
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Soru;

public class SoruServisTests
{
    private readonly Mock<ISoruRepository> _repo = new();
    private readonly Mock<IQuizRepository> _quizRepo = new();
    private readonly SoruServis _servis;
    private readonly Guid _quizId = Guid.NewGuid();

    public SoruServisTests()
    {
        _servis = new SoruServis(_repo.Object, _quizRepo.Object);
        _quizRepo.Setup(r => r.VarMiAsync(_quizId)).ReturnsAsync(true);
    }

    /// <summary>dogruIndeksler: dogru isaretlenecek seceneklerin indeksleri (bos ise hicbiri).</summary>
    private static SoruEkleDto Dto(int secenekSayisi = 4, params int[] dogruIndeksler) => new()
    {
        Metin = "  2 + 2 kac eder? ",
        SureSaniye = 20,
        Puan = 1000,
        Secenekler = Enumerable.Range(0, secenekSayisi)
            .Select(i => new SecenekEkleDto { Metin = $"Secenek {i + 1}", DogruMu = dogruIndeksler.Contains(i) })
            .ToList()
    };

    [Fact]
    public async Task Ekle_GecerliSoru_SirayiOtomatikVerirVeKaydeder()
    {
        // Arrange: quizde zaten 3 soru var
        SoruEntity? kaydedilen = null;
        _repo.Setup(r => r.EnBuyukSiraAsync(_quizId)).ReturnsAsync(3);
        _repo.Setup(r => r.EkleAsync(It.IsAny<SoruEntity>()))
             .Callback<SoruEntity>(s => kaydedilen = s)
             .Returns(Task.CompletedTask);

        // Act
        var sonuc = await _servis.EkleAsync(_quizId, Dto(4, 2));

        // Assert
        Assert.True(sonuc.Basarili);
        Assert.NotNull(kaydedilen);
        Assert.Equal(4, kaydedilen!.Sira);                                   // en buyuk sira + 1
        Assert.Equal(SoruTuru.CoktanSecmeli, kaydedilen.SoruTuru);
        Assert.Equal("2 + 2 kac eder?", kaydedilen.Metin);                   // trim
        Assert.Equal([1, 2, 3, 4], kaydedilen.Secenekler.Select(s => s.Sira)); // secenek siralari
        Assert.True(kaydedilen.Secenekler[2].DogruMu);
        _repo.Verify(r => r.EkleAsync(It.IsAny<SoruEntity>()), Times.Once);  // tek seferde kayit
    }

    [Fact]
    public async Task Ekle_IlkSoru_SiraBirOlur()
    {
        // Arrange
        SoruEntity? kaydedilen = null;
        _repo.Setup(r => r.EnBuyukSiraAsync(_quizId)).ReturnsAsync(0);
        _repo.Setup(r => r.EkleAsync(It.IsAny<SoruEntity>()))
             .Callback<SoruEntity>(s => kaydedilen = s)
             .Returns(Task.CompletedTask);

        // Act
        await _servis.EkleAsync(_quizId, Dto(2, 0));

        // Assert
        Assert.Equal(1, kaydedilen!.Sira);
    }

    [Theory]
    [InlineData()]        // hic dogru yok
    [InlineData(0, 1)]    // iki dogru
    public async Task Ekle_DogruSayisiBirDegil_HataDonerVeKaydetmez(params int[] dogruIndeksler)
    {
        // Act
        var sonuc = await _servis.EkleAsync(_quizId, Dto(4, dogruIndeksler));

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.False(sonuc.QuizBulunamadi);
        _repo.Verify(r => r.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task Ekle_SecenekSayisiAraliktaDegil_HataDonerVeKaydetmez(int secenekSayisi)
    {
        // Act
        var sonuc = await _servis.EkleAsync(_quizId, Dto(secenekSayisi, 0));

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.Contains("2-4", sonuc.Mesaj);
        _repo.Verify(r => r.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Fact]
    public async Task Ekle_QuizYok_QuizBulunamadiDonerVeKaydetmez()
    {
        // Arrange
        var olmayanQuiz = Guid.NewGuid();
        _quizRepo.Setup(r => r.VarMiAsync(olmayanQuiz)).ReturnsAsync(false);

        // Act
        var sonuc = await _servis.EkleAsync(olmayanQuiz, Dto(4, 0));

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.True(sonuc.QuizBulunamadi);
        _repo.Verify(r => r.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Fact]
    public async Task Listele_SorulariSiraylaDoner()
    {
        // Arrange: repository karisik sirada dondurse bile servis siralar
        _repo.Setup(r => r.QuizeGoreListeleAsync(_quizId)).ReturnsAsync(
        [
            new SoruEntity { Metin = "Ikinci", Sira = 2 },
            new SoruEntity { Metin = "Birinci", Sira = 1 }
        ]);

        // Act
        var sonuc = await _servis.ListeleAsync(_quizId);

        // Assert
        Assert.NotNull(sonuc);
        Assert.Equal(["Birinci", "Ikinci"], sonuc!.Select(s => s.Metin));
    }
}
