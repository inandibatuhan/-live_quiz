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
    /// <summary>Kimlik bilgisi (anahtar / oturum) ayarli mi? Ayarli degilse panel kurulum adimlarini gosterir.</summary>
    bool Hazir { get; }

    /// <summary>Kullanilan model.</summary>
    string Model { get; }

    /// <summary>Metin uretir. sema verilirse cevap o JSON semasina uyan bir JSON metnidir.</summary>
    Task<string> UretAsync(string sistem, string istek, JsonElement? sema = null, CancellationToken ct = default);
}

/// <summary>
/// Claude istemcisi. Ayarlar her istekte yeniden okunur: appsettings.Local.json'a anahtar eklenince
/// (reloadOnChange) backend'i yeniden baslatmaya gerek kalmaz.
/// </summary>
public class ClaudeIstemcisi(IConfiguration config, ILogger<ClaudeIstemcisi> logger) : IYapayZekaIstemcisi
{
    /// <summary>Tek istegin en uzun suresi. SDK gecici hatalarda kendisi tekrar dener.</summary>
    private static readonly TimeSpan IstekSuresi = TimeSpan.FromMinutes(3);

    private readonly Lock kilit = new();
    private (string Anahtar, AnthropicClient Client)? onbellek;

    private AsistanAyarlari Ayar => config.GetSection("Asistan").Get<AsistanAyarlari>() ?? new AsistanAyarlari();

    public string Model => string.IsNullOrWhiteSpace(Ayar.Model) ? "claude-opus-5-5" : Ayar.Model.Trim();

    public bool Hazir => IstemciAl() != null;

    /// <summary>`ant auth login` ile tarayicidan giris yapildiysa SDK o oturumu kullanir (anahtar gerekmez).</summary>
    private static bool AntOturumuVar()
    {
        var klasor = Environment.GetEnvironmentVariable("ANTHROPIC_CONFIG_DIR");
        if (string.IsNullOrWhiteSpace(klasor))
            klasor = OperatingSystem.IsWindows()
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Anthropic")
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config", "anthropic");
        // Sadece dosyanin varligina bakilir; icerigi okunmaz
        return Directory.Exists(Path.Combine(klasor, "credentials")) &&
               Directory.EnumerateFiles(Path.Combine(klasor, "credentials"), "*.json").Any();
    }

    private AnthropicClient? IstemciAl()
    {
        var anahtar = Ayar.ApiKey?.Trim() ?? "";
        string kimlik;
        if (anahtar.Length > 0)
        {
            if (anahtar.Contains("...") || !anahtar.StartsWith("sk-ant-"))
                return null; // ornek deger veya yanlis kopyalanmis anahtar
            kimlik = anahtar;
        }
        else if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")) ||
                 !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN")) ||
                 AntOturumuVar())
            kimlik = "<ortam>";
        else
            return null;

        lock (kilit)
        {
            if (onbellek is { } o && o.Anahtar == kimlik)
                return o.Client;
            var client = kimlik == "<ortam>"
                ? new AnthropicClient { Timeout = IstekSuresi }
                : new AnthropicClient { ApiKey = kimlik, Timeout = IstekSuresi };
            onbellek = (kimlik, client);
            return client;
        }
    }

    public async Task<string> UretAsync(string sistem, string istek, JsonElement? sema = null, CancellationToken ct = default)
    {
        var client = IstemciAl() ?? throw new YapayZekaHatasi("Yapay zeka asistanı henüz ayarlanmadı (API anahtarı yok).");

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
            Model = Model,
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
            throw new YapayZekaHatasi("API anahtarı geçersiz veya iptal edilmiş. appsettings.Local.json'daki \"Asistan:ApiKey\" değerini kontrol et.");
        }
        catch (AnthropicForbiddenException ex)
        {
            logger.LogWarning(ex, "Claude API yetki hatasi");
            throw new YapayZekaHatasi("Bu API anahtarının bu işleme izni yok. Anthropic Console'da anahtarın çalışma alanını kontrol et.");
        }
        catch (AnthropicNotFoundException ex)
        {
            logger.LogWarning(ex, "Claude modeli bulunamadi: {Model}", Model);
            throw new YapayZekaHatasi($"\"{Model}\" modeli bu hesapta kullanılamıyor. appsettings'teki \"Asistan:Model\" ayarını kontrol et.");
        }
        catch (AnthropicRateLimitException)
        {
            throw new YapayZekaHatasi("Çok sık istek gönderildi. Bir dakika bekleyip tekrar dene.");
        }
        catch (AnthropicOverloadedException)
        {
            throw new YapayZekaHatasi("Yapay zeka şu an çok yoğun. Biraz sonra tekrar dene.");
        }
        catch (AnthropicServiceException ex) when (ex.Message.Contains("credit balance", StringComparison.OrdinalIgnoreCase))
        {
            throw new YapayZekaHatasi("Anthropic hesabında kredi kalmamış. Console > Billing bölümünden kredi yükledikten sonra tekrar dene.");
        }
        catch (AnthropicServiceException ex)
        {
            logger.LogError(ex, "Claude API hatasi");
            throw new YapayZekaHatasi("Yapay zeka isteği tamamlanamadı. Biraz sonra tekrar dene.");
        }
        catch (AnthropicIOException ex)
        {
            logger.LogError(ex, "Claude API baglanti hatasi");
            throw new YapayZekaHatasi("Yapay zeka servisine bağlanılamadı. İnternet bağlantını kontrol et.");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new YapayZekaHatasi("Yapay zeka zamanında yanıt vermedi. Daha kısa bir metin veya daha az soru ile tekrar dene.");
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
