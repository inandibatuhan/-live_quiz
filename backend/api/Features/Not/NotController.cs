using live_quiz.Features.Not.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Not;

/// <summary>Endpoint'ler: GET/POST /api/notlar, PUT/DELETE /api/notlar/{notId}</summary>
[ApiController]
[Route("api/notlar")]
public class NotController(INotServis servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId)
        => Ok(await servis.ListeleAsync(kullaniciId));

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] NotKaydetDto dto)
        => StatusCode(StatusCodes.Status201Created, await servis.EkleAsync(dto));

    [HttpPut("{notId:guid}")]
    public async Task<IActionResult> Guncelle(Guid notId, [FromBody] NotKaydetDto dto)
    {
        var not = await servis.GuncelleAsync(notId, dto);
        return not == null ? NotFound(new { mesaj = "Not bulunamadı." }) : Ok(not);
    }

    [HttpDelete("{notId:guid}")]
    public async Task<IActionResult> Sil(Guid notId, [FromQuery] Guid kullaniciId)
        => await servis.SilAsync(notId, kullaniciId) ? NoContent() : NotFound(new { mesaj = "Not bulunamadı." });
}

public static class NotFeatureExtensions
{
    public static IServiceCollection AddNotFeature(this IServiceCollection services)
    {
        services.AddScoped<INotServis, NotServis>();
        return services;
    }
}
