using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Asistan;

[ApiController]
[Route("api/asistan")]
public class AsistanController(IAsistanServis servis) : ControllerBase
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
    }
}

public static class AsistanFeature
{
    public static IServiceCollection AddAsistanFeature(this IServiceCollection services, IConfiguration config)
    {
        var ayar = config.GetSection("Asistan").Get<AsistanAyarlari>() ?? new AsistanAyarlari();
        services.AddSingleton(ayar);
        services.AddSingleton<IYapayZekaIstemcisi, ClaudeIstemcisi>();
        services.AddScoped<IAsistanServis, AsistanServis>();
        return services;
    }
}
