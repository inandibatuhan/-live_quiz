using System.Text.Json.Nodes;
using live_quiz.Features.Asistan;

namespace tests.Features.Asistan;

public class AnahtarAyariTests : IDisposable
{
    private readonly string klasor = Directory.CreateTempSubdirectory("lq-ayar").FullName;
    private string Dosya => Path.Combine(klasor, "appsettings.Local.json");

    public void Dispose() => Directory.Delete(klasor, recursive: true);

    [Fact]
    public void DosyaYoksa_OlusturupAnahtariYazar()
    {
        AnahtarAyari.Yaz(Dosya, "sk-ant-api03-deneme-anahtar");

        var kok = JsonNode.Parse(File.ReadAllText(Dosya))!;
        Assert.Equal("sk-ant-api03-deneme-anahtar", kok["Asistan"]!["ApiKey"]!.GetValue<string>());
        Assert.False(File.Exists(Dosya + ".tmp"));
    }

    [Fact]
    public void DigerAyarlariKorur_YorumluDosyayiOkur()
    {
        File.WriteAllText(Dosya, """
        {
          // kendi veritabani sifrem
          "ConnectionStrings": { "Postgres": "Host=x;Password=gizli" },
          "Asistan": { "Model": "claude-opus-5-5" },
        }
        """);

        AnahtarAyari.Yaz(Dosya, "sk-ant-api03-yeni-anahtar-123");

        var kok = JsonNode.Parse(File.ReadAllText(Dosya))!;
        Assert.Equal("Host=x;Password=gizli", kok["ConnectionStrings"]!["Postgres"]!.GetValue<string>());
        Assert.Equal("claude-opus-5-5", kok["Asistan"]!["Model"]!.GetValue<string>());
        Assert.Equal("sk-ant-api03-yeni-anahtar-123", kok["Asistan"]!["ApiKey"]!.GetValue<string>());
    }

    [Fact]
    public void NullVerilirse_AnahtariSiler()
    {
        AnahtarAyari.Yaz(Dosya, "sk-ant-api03-deneme-anahtar");
        AnahtarAyari.Yaz(Dosya, null);

        Assert.Null(JsonNode.Parse(File.ReadAllText(Dosya))!["Asistan"]!["ApiKey"]);
    }

    [Theory]
    [InlineData("sk-ant-api03-abcdefghijklmnop", true)]
    [InlineData("sk-ant-...", false)]
    [InlineData("sk-proj-abcdefghijklmnopqrst", false)]
    [InlineData("sk-ant-api03 abc defghijklmnop", false)]
    [InlineData("sk-ant-kisa", false)]
    public void BicimKontrolu(string anahtar, bool beklenen) => Assert.Equal(beklenen, AnahtarAyari.BicimGecerli(anahtar));
}
