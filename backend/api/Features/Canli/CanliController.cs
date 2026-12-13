using live_quiz.Features.Canli.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Canli;

/// <summary>
/// Sunucu: POST /api/canli/oturumlar, GET /api/canli/oturumlar/{id}?kullaniciId=,
///         POST /api/canli/oturumlar/{id}/ilerle, POST /api/canli/oturumlar/{id}/bitir
/// Oyuncu: POST /api/canli/katil, GET /api/canli/oyuncu/{id}?anahtar=, POST /api/canli/oyuncu/{id}/cevap
/// </summary>
[ApiController]
[Route("api/canli")]
public class CanliController(ICanliServis servis) : ControllerBase
{
    [HttpPost("oturumlar")]
    public async Task<IActionResult> Baslat([FromBody] OturumBaslatDto dto)
        => Cevap(await servis.BaslatAsync(dto), StatusCodes.Status201Created);

    [HttpGet("oturumlar/{oturumId:guid}")]
    public async Task<IActionResult> Sunucu(Guid oturumId, [FromQuery] Guid kullaniciId)
        => Cevap(await servis.SunucuGorunumuAsync(oturumId, kullaniciId));

    [HttpPost("oturumlar/{oturumId:guid}/ilerle")]
    public async Task<IActionResult> Ilerle(Guid oturumId, [FromBody] SunucuIslemDto dto)
        => Cevap(await servis.IlerleAsync(oturumId, dto));

    [HttpPost("oturumlar/{oturumId:guid}/bitir")]
    public async Task<IActionResult> Bitir(Guid oturumId, [FromBody] SunucuIslemDto dto)
        => Cevap(await servis.BitirAsync(oturumId, dto.KullaniciId));

    [HttpPost("katil")]
    public async Task<IActionResult> Katil([FromBody] KatilDto dto)
        => Cevap(await servis.KatilAsync(dto));

    [HttpGet("oyuncu/{katilimciId:guid}")]
    public async Task<IActionResult> Oyuncu(Guid katilimciId, [FromQuery] string anahtar)
        => Cevap(await servis.OyuncuGorunumuAsync(katilimciId, anahtar ?? ""));

    [HttpPost("oyuncu/{katilimciId:guid}/cevap")]
    public async Task<IActionResult> CevapVer(Guid katilimciId, [FromBody] CevapVerDto dto)
        => Cevap(await servis.CevapVerAsync(katilimciId, dto));

    private IActionResult Cevap<T>(CanliSonuc<T> sonuc, int basariKodu = StatusCodes.Status200OK)
        => sonuc.Basarili
            ? StatusCode(basariKodu, sonuc.Veri)
            : StatusCode(sonuc.HataKodu, new { mesaj = sonuc.Hata });
}

public static class CanliFeatureExtensions
{
    public static IServiceCollection AddCanliFeature(this IServiceCollection services)
    {
        services.AddSignalR()
            .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(
                new System.Text.Json.Serialization.JsonStringEnumConverter()));
        services.AddScoped<ICanliBildirim, SignalRCanliBildirim>();
        services.AddScoped<ICanliServis, CanliServis>();
        return services;
    }

    public static WebApplication MapCanliFeature(this WebApplication app)
    {
        app.MapHub<CanliHub>("/hub/canli");
        return app;
    }
}
