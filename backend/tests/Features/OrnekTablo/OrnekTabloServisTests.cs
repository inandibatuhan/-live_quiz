using live_quiz.Features.OrnekTablo;
using live_quiz.Features.OrnekTablo.Dtos;
using Moq;

namespace live_quiz.Tests.Features.OrnekTablo;

/// <summary>
/// ŞABLON BİRİM TEST: Servisinizin tüm CRUD metotlarını veritabanına ihtiyaç duymadan
/// Moq ile hızlıca test eder. Kendi tablonuz için bu testleri kopyalayabilirsiniz.
/// </summary>
public class OrnekTabloServisTests
{
    private readonly Mock<IOrnekTabloRepository> _repo = new();
    private readonly OrnekTabloServis _servis;

    public OrnekTabloServisTests()
    {
        _servis = new OrnekTabloServis(_repo.Object);
    }

    [Fact]
    public async Task EkleAsync_GecerliVeri_KaydederVeDtoDoner()
    {
        // 1. Hazırlık (Arrange)
        var dto = new OrnekTabloEkleDto
        {
            Baslik = "Örnek Başlık",
            Aciklama = "Açıklama metni",
            AktifMi = true
        };

        // 2. Çalıştırma (Act)
        var sonuc = await _servis.EkleAsync(dto);

        // 3. Doğrulama (Assert)
        Assert.NotNull(sonuc);
        Assert.Equal("Örnek Başlık", sonuc.Baslik);
        Assert.Equal("Açıklama metni", sonuc.Aciklama);
        Assert.True(sonuc.AktifMi);
        _repo.Verify(r => r.EkleAsync(It.IsAny<live_quiz.Features.OrnekTablo.OrnekTablo>()), Times.Once);
    }

    [Fact]
    public async Task ListeleAsync_KayitlarVarsa_ListeyiDoner()
    {
        // Arrange
        var liste = new List<live_quiz.Features.OrnekTablo.OrnekTablo>
        {
            new() { Baslik = "Kayıt 1" },
            new() { Baslik = "Kayıt 2" }
        };
        _repo.Setup(r => r.ListeleAsync()).ReturnsAsync(liste);

        // Act
        var sonuc = await _servis.ListeleAsync();

        // Assert
        Assert.Equal(2, sonuc.Count);
        Assert.Equal("Kayıt 1", sonuc[0].Baslik);
    }

    [Fact]
    public async Task GetirByIdAsync_KayitVarsa_DtoDoner()
    {
        // Arrange
        var id = Guid.NewGuid();
        var entity = new live_quiz.Features.OrnekTablo.OrnekTablo { Id = id, Baslik = "Bulunan Kayıt" };
        _repo.Setup(r => r.GetirByIdAsync(id)).ReturnsAsync(entity);

        // Act
        var sonuc = await _servis.GetirByIdAsync(id);

        // Assert
        Assert.NotNull(sonuc);
        Assert.Equal(id, sonuc.Id);
        Assert.Equal("Bulunan Kayıt", sonuc.Baslik);
    }

    [Fact]
    public async Task GuncelleAsync_KayitVarsa_GuncellerVeDtoDoner()
    {
        // Arrange
        var id = Guid.NewGuid();
        var entity = new live_quiz.Features.OrnekTablo.OrnekTablo { Id = id, Baslik = "Eski Başlık" };
        _repo.Setup(r => r.GetirByIdAsync(id)).ReturnsAsync(entity);

        var guncelleDto = new OrnekTabloGuncelleDto
        {
            Baslik = "Yeni Başlık",
            Aciklama = "Yeni Açıklama",
            AktifMi = false
        };

        // Act
        var sonuc = await _servis.GuncelleAsync(id, guncelleDto);

        // Assert
        Assert.NotNull(sonuc);
        Assert.Equal("Yeni Başlık", sonuc.Baslik);
        Assert.False(sonuc.AktifMi);
        _repo.Verify(r => r.GuncelleAsync(entity), Times.Once);
    }

    [Fact]
    public async Task SilAsync_KayitVarsa_SilerVeTrueDoner()
    {
        // Arrange
        var id = Guid.NewGuid();
        var entity = new live_quiz.Features.OrnekTablo.OrnekTablo { Id = id };
        _repo.Setup(r => r.GetirByIdAsync(id)).ReturnsAsync(entity);

        // Act
        var basarili = await _servis.SilAsync(id);

        // Assert
        Assert.True(basarili);
        _repo.Verify(r => r.SilAsync(entity), Times.Once);
    }

    [Fact]
    public async Task SilAsync_KayitYoksa_FalseDoner()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repo.Setup(r => r.GetirByIdAsync(id)).ReturnsAsync((live_quiz.Features.OrnekTablo.OrnekTablo?)null);

        // Act
        var basarili = await _servis.SilAsync(id);

        // Assert
        Assert.False(basarili);
        _repo.Verify(r => r.SilAsync(It.IsAny<live_quiz.Features.OrnekTablo.OrnekTablo>()), Times.Never);
    }
}
