using live_quiz.Features.Not.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Not;

/// <summary>
/// Endpoint'ler: GET/POST /api/notlar, PUT/DELETE /api/notlar/{notId},
/// PUT /api/notlar/{notId}/maddeler/{maddeId} (kutucugu isaretle)
/// </summary>
[ApiController]
[Route("api/notlar")]
public class NotController(INotServis servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId)
        => Ok(await servis.ListeleAsync(kullaniciId));

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] NotKaydetDto dto)
        => Cevap(await servis.EkleAsync(dto), StatusCodes.Status201Created);

    [HttpPut("{notId:guid}")]
    public async Task<IActionResult> Guncelle(Guid notId, [FromBody] NotKaydetDto dto)
        => Cevap(await servis.GuncelleAsync(notId, dto), StatusCodes.Status200OK);

    [HttpPut("{notId:guid}/maddeler/{maddeId:guid}")]
    public async Task<IActionResult> MaddeIsaretle(Guid notId, Guid maddeId, [FromBody] MaddeIsaretleDto dto)
    {
        var not = await servis.MaddeIsaretleAsync(notId, maddeId, dto);
        return not == null ? NotFound(new { mesaj = "Madde bulunamadı." }) : Ok(not);
    }

    [HttpDelete("{notId:guid}")]
    public async Task<IActionResult> Sil(Guid notId, [FromQuery] Guid kullaniciId)
        => await servis.SilAsync(notId, kullaniciId) ? NoContent() : NotFound(new { mesaj = "Not bulunamadı." });

    private IActionResult Cevap(NotSonucu sonuc, int basariKodu)
    {
        if (sonuc.Hata != null) return BadRequest(new { mesaj = sonuc.Hata });
        if (sonuc.Not == null) return NotFound(new { mesaj = "Not bulunamadı." });
        return StatusCode(basariKodu, sonuc.Not);
    }
}

public static class NotFeatureExtensions
{
    public static IServiceCollection AddNotFeature(this IServiceCollection services)
    {
        services.AddScoped<INotServis, NotServis>();
        return services;
    }
}
