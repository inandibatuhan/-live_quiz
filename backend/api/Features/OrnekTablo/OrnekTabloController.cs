using live_quiz.Features.OrnekTablo.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// Dış dünyaya (React, Swagger, mobil vb.) açılan API kontrolcüsüdür.
/// Tüm CRUD (Ekleme, Listeleme, Getirme, Güncelleme, Silme) işlemlerini barındırır.
/// </summary>
[ApiController]
[Route("api/ornek-tablo")]
public class OrnekTabloController(IOrnekTabloServis servis) : ControllerBase
{
    /// <summary>Yeni bir kayıt ekler.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrnekTabloDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ekle([FromBody] OrnekTabloEkleDto dto)
    {
        var sonuc = await servis.EkleAsync(dto);
        return CreatedAtAction(nameof(GetirById), new { id = sonuc.Id }, sonuc);
    }

    /// <summary>Tüm kayıtları listeler.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrnekTabloDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele()
    {
        var liste = await servis.ListeleAsync();
        return Ok(liste);
    }

    /// <summary>Tek bir kaydı ID ile getirir.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrnekTabloDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetirById(Guid id)
    {
        var sonuc = await servis.GetirByIdAsync(id);
        if (sonuc == null)
            return NotFound(new { mesaj = "Kayıt bulunamadı." });

        return Ok(sonuc);
    }

    /// <summary>Mevcut bir kaydı günceller.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrnekTabloDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Guncelle(Guid id, [FromBody] OrnekTabloGuncelleDto dto)
    {
        var sonuc = await servis.GuncelleAsync(id, dto);
        if (sonuc == null)
            return NotFound(new { mesaj = "Güncellenecek kayıt bulunamadı." });

        return Ok(sonuc);
    }

    /// <summary>Mevcut bir kaydı siler.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sil(Guid id)
    {
        var basarili = await servis.SilAsync(id);
        if (!basarili)
            return NotFound(new { mesaj = "Silinecek kayıt bulunamadı." });

        return NoContent();
    }
}
