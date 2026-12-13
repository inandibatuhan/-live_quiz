using System.Text.Json;
using live_quiz.Data;
using live_quiz.Features.Asistan;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace tests.Features.Asistan;

/// <summary>Claude'a gercek istek atilmaz; sahte istemci modelin dondurecegi JSON'u verir.</summary>
public class AsistanServisTests
{
    private static (AsistanServis servis, Mock<IYapayZekaIstemcisi> yz) Kur(string cevapJson)
    {
        var yz = new Mock<IYapayZekaIstemcisi>();
        yz.SetupGet(x => x.Hazir).Returns(true);
        yz.Setup(x => x.UretAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<JsonElement?>(), It.IsAny<CancellationToken>()))
          .ReturnsAsync(cevapJson);
        // Soru uretimi veritabanina dokunmaz; baglam sadece kurucu icin (baglanti acilmaz)
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=yok").Options);
        return (new AsistanServis(db, yz.Object), yz);
    }

    private static SoruUretDto Dto(int adet = 5) => new() { Metin = "Fotosentez bitkilerin isik enerjisini kimyasal enerjiye cevirmesidir.", Adet = adet };

    [Fact]
    public async Task SoruUret_GecerliSorulariDondurur_ve_MetniEtiketIcindeGonderir()
    {
        var (servis, yz) = Kur("""
        {"sorular":[{"metin":" Fotosentez nedir? ","secenekler":[{"metin":"Enerji donusumu","dogruMu":true},{"metin":"Solunum","dogruMu":false},{"metin":"  ","dogruMu":false}],"aciklama":"Metinde geciyor."}]}
        """);

        var sorular = await servis.SoruUretAsync(Dto());

        var s = Assert.Single(sorular);
        Assert.Equal("Fotosentez nedir?", s.Metin);
        Assert.Equal(2, s.Secenekler.Count); // bos secenek atildi
        yz.Verify(x => x.UretAsync(It.IsAny<string>(), It.Is<string>(i => i.Contains("<metin>") && i.Contains("Fotosentez")),
            It.Is<JsonElement?>(j => j.HasValue), It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task SoruUret_TekDogrusuOlmayanVeyaTekSecenekliSorulariEler()
    {
        var (servis, _) = Kur("""
        {"sorular":[
          {"metin":"Iki dogru","secenekler":[{"metin":"a","dogruMu":true},{"metin":"b","dogruMu":true}],"aciklama":""},
          {"metin":"Dogru yok","secenekler":[{"metin":"a","dogruMu":false},{"metin":"b","dogruMu":false}],"aciklama":""},
          {"metin":"Tek secenek","secenekler":[{"metin":"a","dogruMu":true}],"aciklama":""},
          {"metin":"Gecerli","secenekler":[{"metin":"a","dogruMu":false},{"metin":"b","dogruMu":true}],"aciklama":""}
        ]}
        """);

        var sorular = await servis.SoruUretAsync(Dto());

        Assert.Equal("Gecerli", Assert.Single(sorular).Metin);
    }

    [Fact]
    public async Task SoruUret_IstenenAdettenFazlasiniDondurmez()
    {
        var soru = """{"metin":"S","secenekler":[{"metin":"a","dogruMu":true},{"metin":"b","dogruMu":false}],"aciklama":""}""";
        var (servis, _) = Kur($$"""{"sorular":[{{soru}},{{soru}},{{soru}}]}""");

        Assert.Equal(2, (await servis.SoruUretAsync(Dto(adet: 2))).Count);
    }

    [Fact]
    public async Task SoruUret_HicGecerliSoruYoksa_AnlasilirHataVerir()
    {
        var (servis, _) = Kur("""{"sorular":[]}""");

        var hata = await Assert.ThrowsAsync<YapayZekaHatasi>(() => servis.SoruUretAsync(Dto()));
        Assert.Contains("geçerli soru", hata.Message);
    }

    [Fact]
    public async Task SoruUret_BozukJson_AnlasilirHataVerir()
    {
        var (servis, _) = Kur("bu json degil");

        var hata = await Assert.ThrowsAsync<YapayZekaHatasi>(() => servis.SoruUretAsync(Dto()));
        Assert.Contains("okunamadı", hata.Message);
    }

    [Fact]
    public async Task SoruUret_UzunSecenekleriVeritabaniSinirinaKirpar()
    {
        var uzun = new string('x', 900);
        var (servis, _) = Kur($$"""{"sorular":[{"metin":"S","secenekler":[{"metin":"{{uzun}}","dogruMu":true},{"metin":"b","dogruMu":false}],"aciklama":"  "}]}""");

        var s = Assert.Single(await servis.SoruUretAsync(Dto()));
        Assert.Equal(500, s.Secenekler[0].Metin.Length);
        Assert.Null(s.Aciklama);
    }

    [Fact]
    public async Task Ozetle_OtuzdanFazlaNot_AnlasilirHataVerir()
    {
        var (servis, yz) = Kur("{}");
        var dto = new OzetleDto { NotIdleri = Enumerable.Range(0, 31).Select(_ => Guid.NewGuid()).ToList() };

        var hata = await Assert.ThrowsAsync<YapayZekaHatasi>(() => servis.OzetleAsync(dto));
        Assert.Contains("30", hata.Message);
        yz.Verify(x => x.UretAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<JsonElement?>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

public class ClaudeIstemcisiTests
{
    private static ClaudeIstemcisi Istemci(string? anahtar, string? model = null)
    {
        var ayarlar = new Dictionary<string, string?> { ["Asistan:ApiKey"] = anahtar, ["Asistan:Model"] = model };
        var config = new ConfigurationBuilder().AddInMemoryCollection(ayarlar).Build();
        return new ClaudeIstemcisi(config, Microsoft.Extensions.Logging.Abstractions.NullLogger<ClaudeIstemcisi>.Instance);
    }

    private static bool OrtamdaKimlikVar =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")) ||
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN"));

    [Fact]
    public void GecerliBicimdeAnahtar_HazirSayilir_VeModelVarsayilanOpus()
    {
        var i = Istemci("sk-ant-api03-deneme");
        Assert.True(i.Hazir);
        Assert.Equal("claude-opus-5-5", i.Model);
    }

    [Theory]
    [InlineData("sk-ant-...")]   // README'deki ornek deger
    [InlineData("yanlis-anahtar")]
    public void OrnekVeyaBozukAnahtar_HazirSayilmaz(string anahtar)
    {
        Assert.False(Istemci(anahtar).Hazir);
    }

    [Fact]
    public async Task AnahtarYokken_Uret_KurulumMesajiVerir()
    {
        if (OrtamdaKimlikVar) return; // bu makinede ortam anahtari varsa test anlamsiz
        var i = Istemci(null);
        if (i.Hazir) return; // ant ile giris yapilmis
        var hata = await Assert.ThrowsAsync<YapayZekaHatasi>(() => i.UretAsync("s", "i"));
        Assert.Contains("ayarlanmadı", hata.Message);
    }
}
