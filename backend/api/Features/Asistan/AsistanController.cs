using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Asistan;

[ApiController]
[Route("api/asistan")]
public class AsistanController(IAsistanServis servis, ILogger<AsistanController> logger) : ControllerBase
{
    [HttpGet("durum")]
    public IActionResult Durum() => Ok(servis.Durum());

    [HttpPost("ozetle")]
    public Task<IActionResult> Ozetle(OzetleDto dto, CancellationToken ct) => Calistir(() => servis.OzetleAsync(dto, ct));

    [HttpPost("soru-uret")]
    public Task<IActionResult> SoruUret(SoruUretDto dto, CancellationToken ct) => Calistir(() => servis.SoruUretAsync(dto, ct));

    /// <summary>Panelden girilen anahtari dogrular ve kaydeder. Sadece bu bilgisayardan (localhost) cagrilabilir.</summary>
    [HttpPost("anahtar")]
    public async Task<IActionResult> AnahtarKaydet(AnahtarDto dto, [FromServices] IWebHostEnvironment env,
        [FromServices] IConfiguration config, CancellationToken ct)
    {
        if (!YereldenMi())
            return StatusCode(403, new { mesaj = "API anahtarı sadece sunucunun çalıştığı bilgisayardan kaydedilebilir." });

        var anahtar = (dto.ApiKey ?? "").Trim();
        if (!AnahtarAyari.BicimGecerli(anahtar))
            return BadRequest(new { mesaj = "Bu bir Claude API anahtarına benzemiyor. Anahtar \"sk-ant-\" ile başlar." });

        try
        {
            await AnahtarAyari.DogrulaAsync(anahtar, ct);
        }
        catch (YapayZekaHatasi ex)
        {
            return BadRequest(new { mesaj = ex.Message });
        }

        return AyarYaz(env, config, anahtar);
    }

    /// <summary>Kayitli anahtari siler (anahtari degistirmek veya kaldirmak icin).</summary>
    [HttpDelete("anahtar")]
    public IActionResult AnahtarSil([FromServices] IWebHostEnvironment env, [FromServices] IConfiguration config)
    {
        if (!YereldenMi())
            return StatusCode(403, new { mesaj = "API anahtarı sadece sunucunun çalıştığı bilgisayardan değiştirilebilir." });
        return AyarYaz(env, config, null);
    }

    private bool YereldenMi() => HttpContext.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip);

    private IActionResult AyarYaz(IWebHostEnvironment env, IConfiguration config, string? anahtar)
    {
        try
        {
            AnahtarAyari.Yaz(Path.Combine(env.ContentRootPath, "appsettings.Local.json"), anahtar);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException)
        {
            logger.LogError(ex, "appsettings.Local.json yazilamadi");
            return StatusCode(500, new { mesaj = "Ayar dosyası (appsettings.Local.json) yazılamadı. Dosyanın bozuk veya açık olmadığından emin ol." });
        }
        // Dosya izleyicisini beklemeden yeni ayari hemen yukle
        (config as IConfigurationRoot)?.Reload();
        return Ok(servis.Durum());
    }

    private async Task<IActionResult> Calistir<T>(Func<Task<T>> islem)
    {
        if (!servis.Durum().Hazir)
            return StatusCode(503, new { mesaj = "Yapay zeka asistanı henüz ayarlanmadı. Paneldeki alana Claude API anahtarını gir." });
        try
        {
            return Ok(await islem());
        }
        catch (YapayZekaHatasi ex)
        {
            return BadRequest(new { mesaj = ex.Message });
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            return new EmptyResult(); // kullanici sayfayi kapatti
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Asistan beklenmeyen hata");
            return StatusCode(500, new { mesaj = "Asistanda beklenmeyen bir hata oluştu. Tekrar dene." });
        }
    }
}

public record AnahtarDto(string? ApiKey);

public static class AsistanFeature
{
    public static IServiceCollection AddAsistanFeature(this IServiceCollection services)
    {
        services.AddSingleton<IYapayZekaIstemcisi, ClaudeIstemcisi>();
        services.AddScoped<IAsistanServis, AsistanServis>();
        return services;
    }
}
