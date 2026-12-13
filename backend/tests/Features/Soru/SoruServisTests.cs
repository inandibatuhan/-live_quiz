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

public class SoruGuncelleSilTests
{
    private readonly Mock<ISoruRepository> _repo = new();
    private readonly SoruServis _servis;
    private readonly Guid _quizId = Guid.NewGuid();

    public SoruGuncelleSilTests() => _servis = new SoruServis(_repo.Object, new Mock<IQuizRepository>().Object);

    private SoruEntity MevcutSoru(int secenekSayisi)
    {
        var soru = new SoruEntity { QuizId = _quizId, Metin = "Eski", Puan = 100, SureSaniye = 10, Sira = 1 };
        soru.Secenekler = Enumerable.Range(1, secenekSayisi)
            .Select(i => new Secenek { SoruId = soru.Id, Metin = $"E{i}", Sira = i, DogruMu = i == 1 }).ToList();
        _repo.Setup(r => r.GetirAsync(_quizId, soru.Id)).ReturnsAsync(soru);
        return soru;
    }

    private static SoruEkleDto Dto(int n, int dogru) => new()
    {
        Metin = " Yeni ", SureSaniye = 30, Puan = 2000,
        Secenekler = Enumerable.Range(0, n).Select(i => new SecenekEkleDto { Metin = $"Y{i + 1}", DogruMu = i == dogru }).ToList()
    };

    [Fact]
    public async Task Guncelle_CevapPuanVeSecenekleriDegistirir_FazlaSecenegiSiler()
    {
        var soru = MevcutSoru(4);

        var sonuc = await _servis.GuncelleAsync(_quizId, soru.Id, Dto(3, 2));

        Assert.True(sonuc.Basarili);
        Assert.Equal("Yeni", soru.Metin);
        Assert.Equal(2000, soru.Puan);
        Assert.Equal(30, soru.SureSaniye);
        Assert.Equal(["Y1", "Y2", "Y3"], soru.Secenekler.OrderBy(s => s.Sira).Select(s => s.Metin));
        Assert.True(soru.Secenekler.Single(s => s.DogruMu).Sira == 3); // dogru cevap degisti
        _repo.Verify(r => r.SecenekSilAsync(It.Is<Secenek>(s => s.Sira == 4)), Times.Once);
        _repo.Verify(r => r.KaydetAsync(), Times.Once);
    }

    [Fact]
    public async Task Guncelle_SecenekEkler()
    {
        var soru = MevcutSoru(2);
        await _servis.GuncelleAsync(_quizId, soru.Id, Dto(4, 0));
        Assert.Equal([1, 2, 3, 4], soru.Secenekler.OrderBy(s => s.Sira).Select(s => s.Sira));
    }

    [Fact]
    public async Task Guncelle_GecersizSecenekler_KaydetmezSoruYoksa404()
    {
        var soru = MevcutSoru(2);
        Assert.False((await _servis.GuncelleAsync(_quizId, soru.Id, Dto(1, 0))).Basarili);
        Assert.True((await _servis.GuncelleAsync(_quizId, Guid.NewGuid(), Dto(2, 0))).QuizBulunamadi);
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    [Fact]
    public async Task Sil_SoftDeleteYapar()
    {
        var soru = MevcutSoru(2);
        Assert.True(await _servis.SilAsync(_quizId, soru.Id));
        Assert.NotNull(soru.SilinmeTarihi);
        Assert.False(await _servis.SilAsync(_quizId, Guid.NewGuid()));
    }
}

public class SoruDeposuTopluTests
{
    private readonly Mock<ISoruRepository> _repo = new();
    private readonly Mock<IQuizRepository> _quizRepo = new();
    private readonly SoruServis _servis;
    private readonly Guid _kullanici = Guid.NewGuid();

    public SoruDeposuTopluTests() => _servis = new SoruServis(_repo.Object, _quizRepo.Object);

    private List<SoruEntity> Sorular(int n)
    {
        var liste = Enumerable.Range(1, n).Select(i => new SoruEntity { Metin = $"S{i}", Sira = i }).ToList();
        _repo.Setup(r => r.KullanicininSorulariAsync(_kullanici, It.IsAny<IReadOnlyCollection<Guid>>()))
             .ReturnsAsync(liste);
        return liste;
    }

    [Fact]
    public async Task TopluTasi_SorularKlasoreGider()
    {
        var klasor = Guid.NewGuid();
        var sorular = Sorular(3);
        _repo.Setup(r => r.KlasorGecerliMiAsync(klasor, _kullanici)).ReturnsAsync(true);

        var sonuc = await _servis.TopluTasiAsync(new() { KullaniciId = _kullanici, KlasorId = klasor, SoruIdleri = sorular.Select(s => s.Id).ToList() });

        Assert.Equal(3, sonuc!.Etkilenen);
        Assert.All(sorular, s => Assert.Equal(klasor, s.KlasorId));
        _repo.Verify(r => r.KaydetAsync(), Times.Once);
    }

    [Fact]
    public async Task TopluTasi_BaskasininKlasoru_Reddedilir()
    {
        Sorular(1);
        var sonuc = await _servis.TopluTasiAsync(new() { KullaniciId = _kullanici, KlasorId = Guid.NewGuid(), SoruIdleri = [Guid.NewGuid()] });
        Assert.Null(sonuc);
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    [Fact]
    public async Task TopluSil_SadeceKullanicininSorulariSilinir()
    {
        var sorular = Sorular(2);
        var sonuc = await _servis.TopluSilAsync(new() { KullaniciId = _kullanici, SoruIdleri = [sorular[0].Id, sorular[1].Id, Guid.NewGuid()] });
        Assert.Equal(2, sonuc.Etkilenen);
        Assert.All(sorular, s => Assert.NotNull(s.SilinmeTarihi));
    }

    [Fact]
    public async Task TopluKopyala_BaskasininQuizine_Reddedilir()
    {
        var hedef = Guid.NewGuid();
        _repo.Setup(r => r.QuizSahibiAsync(hedef)).ReturnsAsync(Guid.NewGuid());
        Assert.Null(await _servis.TopluKopyalaAsync(new() { KullaniciId = _kullanici, HedefQuizId = hedef, SoruIdleri = [Guid.NewGuid()] }));
    }
}
