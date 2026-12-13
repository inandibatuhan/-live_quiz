using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Kullanici;

/// <summary>
/// Endpoint'ler: POST /api/kullanici/kayit, /giris, /sifremi-unuttum, /sifre-yenile
/// </summary>
[ApiController]
[Route("api/kullanici")]
public class KullaniciController(
    IKullaniciServis servis,
    IWebHostEnvironment ortam,
    IConfiguration ayarlar,
    ILogger<KullaniciController> log) : ControllerBase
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

    /// <summary>
    /// Sifre yenileme baglantisi olusturur. E-posta altyapisi olmadigi icin baglanti
    /// sunucu loguna yazilir ve SADECE Development ortaminda cevapta da doner.
    /// </summary>
    [HttpPost("sifremi-unuttum")]
    public async Task<IActionResult> SifremiUnuttum([FromBody] SifremiUnuttumDto dto)
    {
        var sonuc = await servis.SifremiUnuttumAsync(dto);
        string? baglanti = null;
        if (sonuc.Token != null)
        {
            var frontend = ayarlar["Uygulama:FrontendAdresi"] ?? "http://localhost:5173";
            baglanti = $"{frontend.TrimEnd('/')}/sifre-yenile?token={sonuc.Token}";
            log.LogInformation("Sifre yenileme baglantisi olusturuldu: {Baglanti}", baglanti);
        }

        return Ok(new
        {
            mesaj = sonuc.Mesaj,
            gelistirmeBaglantisi = ortam.IsDevelopment() ? baglanti : null
        });
    }

    [HttpPost("sifre-yenile")]
    public async Task<IActionResult> SifreYenile([FromBody] SifreYenileDto dto)
    {
        var sonuc = await servis.SifreYenileAsync(dto);
        return sonuc.Basarili ? Ok(sonuc) : BadRequest(sonuc);
    }
}
