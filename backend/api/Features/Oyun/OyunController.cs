using live_quiz.Features.Oyun.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Oyun;

/// <summary>
/// Canli oyun uc noktalari. Hepsi bir oturuma aittir: /api/oturumlar/{oturumId}/...
/// Kural hatasi 400, oturum yoksa 404, ayni soruya ikinci cevap 409 doner.
/// </summary>
[ApiController]
[Route("api/oturumlar/{oturumId:guid}")]
public class OyunController(IOyunServis servis) : ControllerBase
{
    /// <summary>Lobi -> 1. soruyu baslatir.</summary>
    [HttpPost("baslat")]
    [ProducesResponseType<OyunDurumDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Baslat(Guid oturumId)
        => Calistir(() => servis.BaslatAsync(oturumId));

    /// <summary>Sonraki soruya gecer; soru kalmadiysa oyunu bitirir. beklenenSira: cift tiklamada soru atlanmasin.</summary>
    [HttpPost("sonraki-soru")]
    [ProducesResponseType<OyunDurumDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> SonrakiSoru(Guid oturumId, [FromQuery] int? beklenenSira)
        => Calistir(() => servis.SonrakiSoruAsync(oturumId, beklenenSira));

    /// <summary>Anlik oturum ve aktif soru bilgisi (ekranlar 2 sn'de bir sorgular).</summary>
    [HttpGet("durum")]
    [ProducesResponseType<OyunDurumDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Durum(Guid oturumId)
        => Calistir(() => servis.DurumGetirAsync(oturumId));

    /// <summary>Oyuncunun cevabini kaydeder ve puanlar.</summary>
    [HttpPost("cevapla")]
    [ProducesResponseType<CevapSonucDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cevapla(Guid oturumId, [FromBody] CevapGonderDto dto)
    {
        var sonuc = await servis.CevaplaAsync(oturumId, dto);
        return sonuc.Basarili ? Ok(sonuc) : StatusCode(sonuc.HataKodu, new { mesaj = sonuc.Mesaj });
    }

    /// <summary>Final siralamasi ve soru istatistikleri.</summary>
    [HttpGet("sonuclar")]
    [ProducesResponseType<OturumSonucDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sonuclar(Guid oturumId)
    {
        var sonuc = await servis.SonuclariGetirAsync(oturumId);
        return sonuc == null ? NotFound(new { mesaj = "Oturum bulunamadı." }) : Ok(sonuc);
    }

    /// <summary>Gorevde yok (ek): lobiyi kapatir veya oyunu erken bitirir.</summary>
    [HttpPost("bitir")]
    [ProducesResponseType<OyunDurumDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Bitir(Guid oturumId)
        => Calistir(() => servis.BitirAsync(oturumId));

    /// <summary>null -> 404, OyunKuraliHatasi -> 400, digeri -> 200.</summary>
    private async Task<IActionResult> Calistir(Func<Task<OyunDurumDto?>> islem)
    {
        try
        {
            var durum = await islem();
            return durum == null ? NotFound(new { mesaj = "Oturum bulunamadı." }) : Ok(durum);
        }
        catch (OyunKuraliHatasi hata)
        {
            return BadRequest(new { mesaj = hata.Message });
        }
    }
}
