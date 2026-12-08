using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Kullanici;

/// <summary>Endpoint'ler: POST /api/kullanici/kayit, POST /api/kullanici/giris</summary>
[ApiController]
[Route("api/kullanici")]
public class KullaniciController(IKullaniciServis servis) : ControllerBase
{
    [HttpPost("kayit")]
    [ProducesResponseType(typeof(KayitSonucu), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(KayitSonucu), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Kayit([FromBody] KayitDto dto)
    {
        // [ApiController] gecersiz modelde otomatik 400 dondurur.
        var sonuc = await servis.KaydetAsync(dto);
        if (!sonuc.Basarili)
            return Conflict(sonuc);

        return StatusCode(StatusCodes.Status201Created, sonuc);
    }

    [HttpPost("giris")]
    [ProducesResponseType(typeof(GirisSonucu), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GirisSonucu), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Giris([FromBody] GirisDto dto)
    {
        var sonuc = await servis.GirisYapAsync(dto);
        if (!sonuc.Basarili)
            return BadRequest(sonuc);

        return Ok(sonuc);
    }
}
