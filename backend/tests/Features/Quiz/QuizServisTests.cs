using live_quiz.Features.Quiz;
using live_quiz.Features.Quiz.Dtos;
using Moq;
// "Quiz" hem namespace hem sinif adi oldugu icin entity'ye takma ad veriyoruz
using QuizEntity = live_quiz.Features.Quiz.Quiz;
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Quiz;

public class QuizServisTests
{
    private readonly Mock<IQuizRepository> _repo = new();
    private readonly QuizServis _servis;

    public QuizServisTests()
    {
        _servis = new QuizServis(_repo.Object);
    }

    private static QuizEkleDto GecerliDto(Guid kullaniciId) => new()
    {
        KullaniciId = kullaniciId,
        Baslik = "  Hafta 2 Quizi ",
        Aciklama = "Ilk quiz",
        VarsayilanPuanlamaTuru = PuanlamaTuru.HizaBagli,
        VarsayilanSureSaniye = 30
    };

    [Fact]
    public async Task Ekle_KullaniciVar_QuiziKaydederVeDtoDoner()
    {
        // Arrange
        var kullaniciId = Guid.NewGuid();
        QuizEntity? kaydedilen = null;
        _repo.Setup(r => r.KullaniciVarMiAsync(kullaniciId)).ReturnsAsync(true);
        _repo.Setup(r => r.EkleAsync(It.IsAny<QuizEntity>()))
             .Callback<QuizEntity>(q => kaydedilen = q)
             .Returns(Task.CompletedTask);

        // Act
        var sonuc = await _servis.EkleAsync(GecerliDto(kullaniciId));

        // Assert
        Assert.NotNull(sonuc);
        Assert.Equal("Hafta 2 Quizi", sonuc.Baslik);              // trim
        Assert.Equal(PuanlamaTuru.HizaBagli, sonuc.VarsayilanPuanlamaTuru);
        Assert.Equal(0, sonuc.SoruSayisi);
        Assert.NotNull(kaydedilen);
        Assert.Equal(kullaniciId, kaydedilen!.KullaniciId);
        _repo.Verify(r => r.EkleAsync(It.IsAny<QuizEntity>()), Times.Once);
    }

    [Fact]
    public async Task Ekle_KullaniciYok_NullDonerVeKaydetmez()
    {
        // Arrange
        _repo.Setup(r => r.KullaniciVarMiAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        // Act
        var sonuc = await _servis.EkleAsync(GecerliDto(Guid.NewGuid()));

        // Assert
        Assert.Null(sonuc);
        _repo.Verify(r => r.EkleAsync(It.IsAny<QuizEntity>()), Times.Never);
    }

    [Fact]
    public async Task Listele_SadeceIlgiliKullanicininQuizleriniDoner()
    {
        // Arrange: repository sadece istenen kullanicinin quizlerini dondurur
        var ayse = Guid.NewGuid();
        var mehmet = Guid.NewGuid();
        _repo.Setup(r => r.KullaniciyaGoreListeleAsync(ayse)).ReturnsAsync(
        [
            new QuizEntity { KullaniciId = ayse, Baslik = "Ayse Quiz 2", Sorular = [new SoruEntity(), new SoruEntity()] },
            new QuizEntity { KullaniciId = ayse, Baslik = "Ayse Quiz 1" }
        ]);
        _repo.Setup(r => r.KullaniciyaGoreListeleAsync(mehmet)).ReturnsAsync(
        [
            new QuizEntity { KullaniciId = mehmet, Baslik = "Mehmet Quiz" }
        ]);

        // Act
        var sonuc = await _servis.ListeleAsync(ayse);

        // Assert
        Assert.Equal(2, sonuc.Count);
        Assert.DoesNotContain(sonuc, q => q.Baslik == "Mehmet Quiz");
        Assert.Equal(2, sonuc[0].SoruSayisi);
        _repo.Verify(r => r.KullaniciyaGoreListeleAsync(ayse), Times.Once);
        _repo.Verify(r => r.KullaniciyaGoreListeleAsync(mehmet), Times.Never);
    }

    [Fact]
    public async Task DetayGetir_QuizYok_NullDoner()
    {
        // Arrange
        _repo.Setup(r => r.SorularlaGetirAsync(It.IsAny<Guid>())).ReturnsAsync((QuizEntity?)null);

        // Act
        var sonuc = await _servis.DetayGetirAsync(Guid.NewGuid());

        // Assert
        Assert.Null(sonuc);
    }
}
