using live_quiz.Features.Soru.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Soru;

/// <summary>Endpoint'ler: GET ve POST /api/quizler/{quizId}/sorular</summary>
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
    {
        var sonuc = await servis.EkleAsync(quizId, dto);
        if (sonuc.QuizBulunamadi)
            return NotFound(sonuc);
        if (!sonuc.Basarili)
            return BadRequest(sonuc);

        return StatusCode(StatusCodes.Status201Created, sonuc.Soru);
    }
}
