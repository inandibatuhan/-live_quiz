using live_quiz.Features.Oturum.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Oturum;

/// <summary>Endpoint'ler: POST /api/oturumlar, POST /api/oturumlar/katil, GET /api/oturumlar/{oturumId}</summary>
[ApiController]
[Route("api/oturumlar")]
public class OturumController(IOturumServis servis) : ControllerBase
{
    /// <summary>Yeni oturum acar ve 6 karakterli katilim kodu uretir.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OturumDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Olustur([FromBody] OturumOlusturDto dto)
    {
        var sonuc = await servis.OlusturAsync(dto);
        if (!sonuc.Basarili)
            return StatusCode(sonuc.HataKodu, new { mesaj = sonuc.Hata });

        return CreatedAtAction(nameof(DetayGetir), new { oturumId = sonuc.Oturum!.Id }, sonuc.Oturum);
    }

    /// <summary>Kod + takma ad ile lobiye katilir (uyelik gerekmez).</summary>
    [HttpPost("katil")]
    [ProducesResponseType(typeof(KatilimBilgisiDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Katil([FromBody] OturumaKatilDto dto)
    {
        var sonuc = await servis.KatilAsync(dto);
        return sonuc.Basarili
            ? StatusCode(StatusCodes.Status201Created, sonuc.Katilim)
            : StatusCode(sonuc.HataKodu, new { mesaj = sonuc.Hata });
    }

    /// <summary>Oturum bilgisi ve katilimci listesi (lobi ekrani).</summary>
    [HttpGet("{oturumId:guid}")]
    [ProducesResponseType(typeof(OturumDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DetayGetir(Guid oturumId)
    {
        var oturum = await servis.DetayGetirAsync(oturumId);
        return oturum == null ? NotFound(new { mesaj = "Oturum bulunamadı." }) : Ok(oturum);
    }
}
