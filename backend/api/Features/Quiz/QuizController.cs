using live_quiz.Features.Quiz.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Quiz;

/// <summary>Endpoint'ler: GET /api/quizler?kullaniciId=, POST /api/quizler, GET /api/quizler/{quizId}</summary>
[ApiController]
[Route("api/quizler")]
public class QuizController(IQuizServis servis) : ControllerBase
{
    /// <summary>Kullanicinin quizlerini listeler (en yeni en ustte).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<QuizDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId)
    {
        return Ok(await servis.ListeleAsync(kullaniciId));
    }

    /// <summary>Yeni quiz olusturur.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(QuizDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ekle([FromBody] QuizEkleDto dto)
    {
        var sonuc = await servis.EkleAsync(dto);
        if (sonuc == null)
            return BadRequest(new { mesaj = "Kullanıcı bulunamadı." });

        return CreatedAtAction(nameof(DetayGetir), new { quizId = sonuc.Id }, sonuc);
    }

    /// <summary>Quiz detayini sorulari ve secenekleriyle getirir.</summary>
    [HttpGet("{quizId:guid}")]
    [ProducesResponseType(typeof(QuizDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DetayGetir(Guid quizId)
    {
        var detay = await servis.DetayGetirAsync(quizId);
        if (detay == null)
            return NotFound(new { mesaj = "Quiz bulunamadı." });

        return Ok(detay);
    }

    /// <summary>Quiz bilgilerini gunceller.</summary>
    [HttpPut("{quizId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Guncelle(Guid quizId, [FromBody] QuizGuncelleDto dto)
        => await servis.GuncelleAsync(quizId, dto) ? NoContent() : NotFound(new { mesaj = "Quiz bulunamadı." });

    /// <summary>Quizi siler (soft delete).</summary>
    [HttpDelete("{quizId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sil(Guid quizId)
        => await servis.SilAsync(quizId) ? NoContent() : NotFound(new { mesaj = "Quiz bulunamadı." });
}
