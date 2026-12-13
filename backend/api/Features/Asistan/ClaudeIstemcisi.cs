using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;

namespace live_quiz.Features.Asistan;

/// <summary>appsettings "Asistan" bolumu. Anahtar appsettings.Local.json'a (git'e gitmez) veya ANTHROPIC_API_KEY ortam degiskenine yazilir.</summary>
public class AsistanAyarlari
{
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "claude-opus-5-5";
}

/// <summary>Yapay zeka cagrisi basarisiz oldugunda kullaniciya gosterilecek mesajla firlatilir.</summary>
public class YapayZekaHatasi(string mesaj) : Exception(mesaj);

/// <summary>Testlerde sahte istemci verilebilsin diye Claude cagrisi bu arayuzun arkasinda.</summary>
public interface IYapayZekaIstemcisi
{
    /// <summary>Anahtar ayarli mi? (Ayarli degilse panel kurulum talimati gosterir.)</summary>
    bool Hazir { get; }

    /// <summary>Metin uretir. sema verilirse cevap o JSON semasina uyan bir JSON metnidir.</summary>
    Task<string> UretAsync(string sistem, string istek, JsonElement? sema = null, CancellationToken ct = default);
}

public class ClaudeIstemcisi(AsistanAyarlari ayar, ILogger<ClaudeIstemcisi> logger) : IYapayZekaIstemcisi
{
    private readonly AnthropicClient? client = OlusturIstemci(ayar);

    public bool Hazir => client != null;

    private static AnthropicClient? OlusturIstemci(AsistanAyarlari ayar)
    {
        if (!string.IsNullOrWhiteSpace(ayar.ApiKey))
            return new AnthropicClient { ApiKey = ayar.ApiKey };
        // Ortam degiskeni (ANTHROPIC_API_KEY / ANTHROPIC_AUTH_TOKEN) varsa SDK kendisi okur
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")) ||
            !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN")))
            return new AnthropicClient();
        return null;
    }

    public async Task<string> UretAsync(string sistem, string istek, JsonElement? sema = null, CancellationToken ct = default)
    {
        if (client == null)
            throw new YapayZekaHatasi("Yapay zeka asistanı henüz ayarlanmadı (API anahtarı yok).");

        var cikti = new BetaOutputConfig { Effort = Effort.Medium };
        if (sema is { } s)
            cikti = cikti with
            {
                Format = new BetaJsonOutputFormat
                {
                    Schema = s.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone()),
                },
            };

        var parametreler = new MessageCreateParams
        {
            Model = ayar.Model,
            MaxTokens = 16000,
            System = sistem,
            OutputConfig = cikti,
            // Guvenlik siniflandiricisi istegi reddederse sunucu uygun modele otomatik dusurur
            Betas = [AnthropicBeta.ServerSideFallback2026_07_01],
            Fallbacks = new Default(),
            Messages = [new BetaUserMessageParam { Content = istek }],
        };

        BetaMessage cevap;
        try
        {
            cevap = await client.Beta.Messages.Create(parametreler, ct);
        }
        catch (AnthropicUnauthorizedException)
        {
            throw new YapayZekaHatasi("Yapay zeka API anahtarı geçersiz. appsettings.Local.json'daki anahtarı kontrol et.");
        }
        catch (AnthropicRateLimitException)
        {
            throw new YapayZekaHatasi("Yapay zeka şu an çok yoğun. Biraz sonra tekrar dene.");
        }
        catch (AnthropicServiceException ex)
        {
            logger.LogError(ex, "Claude API hatasi");
            throw new YapayZekaHatasi("Yapay zeka servisine ulaşılamadı. Biraz sonra tekrar dene.");
        }
        catch (AnthropicIOException ex)
        {
            logger.LogError(ex, "Claude API baglanti hatasi");
            throw new YapayZekaHatasi("Yapay zeka servisine bağlanılamadı. İnternet bağlantını kontrol et.");
        }

        if (cevap.StopReason == "refusal")
            throw new YapayZekaHatasi("Yapay zeka bu içerik için yanıt vermedi. Metni değiştirip tekrar dene.");
        if (cevap.StopReason == "max_tokens")
            throw new YapayZekaHatasi("Yanıt çok uzun oldu. Daha kısa bir metin veya daha az soru dene.");

        var metin = string.Concat(cevap.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(t => t.Text)).Trim();
        if (metin.Length == 0)
            throw new YapayZekaHatasi("Yapay zeka boş yanıt döndü. Tekrar dene.");
        return metin;
    }
}
