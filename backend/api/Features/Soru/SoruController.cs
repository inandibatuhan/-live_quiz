using live_quiz.Features.Soru.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Soru;

/// <summary>Endpoint'ler: /api/quizler/{quizId}/sorular (listele, ekle, guncelle, sil, kopyala)</summary>
[ApiController]
[Route("api/quizler/{quizId:guid}/sorular")]
public class SoruController(ISoruServis servis) : ControllerBase
{
    /// <summary>Quizin sorularini sirali getirir.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<SoruDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listele(Guid quizId)
    {
        var sorular = await servis.ListeleAsync(quizId);
        if (sorular == null)
            return NotFound(new { mesaj = "Quiz bulunamadı." });

        return Ok(sorular);
    }

    /// <summary>Quize coktan secmeli soru ekler.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SoruDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(SoruSonucu), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(SoruSonucu), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ekle(Guid quizId, [FromBody] SoruEkleDto dto)
        => SonucaCevir(await servis.EkleAsync(quizId, dto), StatusCodes.Status201Created);

    /// <summary>Soruyu (metin, sure, puan, secenekler ve dogru cevap) gunceller.</summary>
    [HttpPut("{soruId:guid}")]
    [ProducesResponseType(typeof(SoruDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(SoruSonucu), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(SoruSonucu), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Guncelle(Guid quizId, Guid soruId, [FromBody] SoruEkleDto dto)
        => SonucaCevir(await servis.GuncelleAsync(quizId, soruId, dto), StatusCodes.Status200OK);

    /// <summary>Soruyu siler (soft delete).</summary>
    [HttpDelete("{soruId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sil(Guid quizId, Guid soruId)
        => await servis.SilAsync(quizId, soruId) ? NoContent() : NotFound(new { mesaj = "Soru bulunamadı." });

    /// <summary>Soru Deposu'ndan bir soruyu bu quizin sonuna kopyalar.</summary>
    [HttpPost("kopyala")]
    [ProducesResponseType(typeof(SoruDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(SoruSonucu), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Kopyala(Guid quizId, [FromBody] SoruKopyalaDto dto)
        => SonucaCevir(await servis.KopyalaAsync(quizId, dto.KaynakSoruId), StatusCodes.Status201Created);

    private IActionResult SonucaCevir(SoruSonucu sonuc, int basariKodu)
    {
        if (sonuc.QuizBulunamadi)
            return NotFound(sonuc);
        if (!sonuc.Basarili)
            return BadRequest(sonuc);
        return StatusCode(basariKodu, sonuc.Soru);
    }
}

/// <summary>Endpoint: GET /api/sorular?kullaniciId=&amp;ara= (Soru Deposu)</summary>
[ApiController]
[Route("api/sorular")]
public class SoruDeposuController(ISoruServis servis) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<SoruDeposuDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId, [FromQuery] string? ara)
        => Ok(await servis.DepoListeleAsync(kullaniciId, ara));

    /// <summary>Secili sorulari klasore tasir (klasorId bos = klasorden cikar).</summary>
    [HttpPost("toplu/tasi")]
    public async Task<IActionResult> TopluTasi([FromBody] TopluSoruDto dto)
    {
        var sonuc = await servis.TopluTasiAsync(dto);
        return sonuc == null ? NotFound(new { mesaj = "Klasör bulunamadı." }) : Ok(sonuc);
    }

    /// <summary>Secili sorulari bir quize kopyalar.</summary>
    [HttpPost("toplu/kopyala")]
    public async Task<IActionResult> TopluKopyala([FromBody] TopluSoruDto dto)
    {
        var sonuc = await servis.TopluKopyalaAsync(dto);
        return sonuc == null ? NotFound(new { mesaj = "Hedef quiz bulunamadı." }) : Ok(sonuc);
    }

    /// <summary>Secili sorulari siler.</summary>
    [HttpPost("toplu/sil")]
    public async Task<IActionResult> TopluSil([FromBody] TopluSoruDto dto)
        => Ok(await servis.TopluSilAsync(dto));
}
