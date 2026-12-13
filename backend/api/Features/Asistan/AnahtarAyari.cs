using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic;
using Anthropic.Exceptions;

namespace live_quiz.Features.Asistan;

/// <summary>
/// Panelden girilen API anahtarini dogrular ve appsettings.Local.json'a yazar (bu dosya git'e gitmez).
/// </summary>
public static class AnahtarAyari
{
    public static bool BicimGecerli(string anahtar) =>
        anahtar.StartsWith("sk-ant-") && anahtar.Length >= 20 && !anahtar.Contains("...") && !anahtar.Any(char.IsWhiteSpace);

    /// <summary>Ucretsiz bir istekle (model listesi) anahtarin Anthropic tarafindan kabul edildigini kontrol eder.</summary>
    public static async Task DogrulaAsync(string anahtar, CancellationToken ct)
    {
        var client = new AnthropicClient { ApiKey = anahtar, Timeout = TimeSpan.FromSeconds(30) };
        try
        {
            await client.Models.List(cancellationToken: ct);
        }
        catch (AnthropicUnauthorizedException)
        {
            throw new YapayZekaHatasi("Anthropic bu anahtarı kabul etmedi. Anahtarı Console'dan tekrar kopyalayıp yapıştır.");
        }
        catch (AnthropicForbiddenException)
        {
            throw new YapayZekaHatasi("Bu anahtarın Claude API'ye erişim izni yok. Console'da anahtarın çalışma alanını kontrol et.");
        }
        catch (AnthropicIOException)
        {
            throw new YapayZekaHatasi("Anthropic'e bağlanılamadı. İnternet bağlantını kontrol edip tekrar dene.");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new YapayZekaHatasi("Anthropic zamanında yanıt vermedi. Tekrar dene.");
        }
        catch (AnthropicServiceException)
        {
            throw new YapayZekaHatasi("Anahtar şu an doğrulanamadı. Biraz sonra tekrar dene.");
        }
    }

    /// <summary>Dosyadaki diger ayarlari koruyarak "Asistan:ApiKey" degerini yazar; null ise siler.</summary>
    public static void Yaz(string dosya, string? anahtar)
    {
        JsonObject kok = [];
        if (File.Exists(dosya))
        {
            var mevcut = JsonNode.Parse(File.ReadAllText(dosya), documentOptions: new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            });
            kok = mevcut as JsonObject ?? throw new InvalidOperationException("appsettings.Local.json bir JSON nesnesi değil.");
        }

        if (kok["Asistan"] is not JsonObject asistan)
            kok["Asistan"] = asistan = [];
        if (anahtar == null)
            asistan.Remove("ApiKey");
        else
            asistan["ApiKey"] = anahtar;

        // Once gecici dosyaya yaz, sonra degistir: yarim kalmis dosya olusmaz
        var gecici = dosya + ".tmp";
        File.WriteAllText(gecici, kok.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        File.Move(gecici, dosya, overwrite: true);
    }
}
