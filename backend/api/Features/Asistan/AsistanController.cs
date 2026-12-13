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

    private async Task<IActionResult> Calistir<T>(Func<Task<T>> islem)
    {
        if (!servis.Durum().Hazir)
            return StatusCode(503, new { mesaj = "Yapay zeka asistanı henüz ayarlanmadı. Kurulum adımları README dosyasında (Yapay Zeka Asistanı bölümü)." });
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

public static class AsistanFeature
{
    public static IServiceCollection AddAsistanFeature(this IServiceCollection services)
    {
        services.AddSingleton<IYapayZekaIstemcisi, ClaudeIstemcisi>();
        services.AddScoped<IAsistanServis, AsistanServis>();
        return services;
    }
}
