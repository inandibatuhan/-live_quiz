using System.ComponentModel.DataAnnotations;
using live_quiz.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Klasor;

public class KlasorKaydetDto
{
    public Guid KullaniciId { get; set; }

    [EnumDataType(typeof(KlasorTuru), ErrorMessage = "Geçersiz klasör türü.")]
    public KlasorTuru Tur { get; set; }

    [Required(ErrorMessage = "Klasör adı zorunludur.")]
    [StringLength(60, MinimumLength = 1, ErrorMessage = "Klasör adı en fazla 60 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    public string? Renk { get; set; }
}

/// <summary>Klasor + icindeki kayit sayisi</summary>
public record KlasorDto(Guid Id, KlasorTuru Tur, string Ad, string Renk, int KayitSayisi);

public interface IKlasorServis
{
    Task<List<KlasorDto>> ListeleAsync(Guid kullaniciId, KlasorTuru tur);
    /// <summary>Ayni isimde klasor varsa null.</summary>
    Task<KlasorDto?> EkleAsync(KlasorKaydetDto dto);
    /// <summary>(sonuc, hata): bulunamadi -> (null, null); isim cakismasi -> (null, mesaj)</summary>
    Task<(KlasorDto? Klasor, string? Hata)> GuncelleAsync(Guid id, KlasorKaydetDto dto);
    /// <summary>Klasor silinir, icindekiler silinmez: "Klasorsuz"e duser.</summary>
    Task<bool> SilAsync(Guid id, Guid kullaniciId);
    /// <summary>Klasor bu kullaniciya ve bu ture ait mi (null = klasorsuz, gecerli).</summary>
    Task<bool> GecerliMiAsync(Guid? klasorId, Guid kullaniciId, KlasorTuru tur);
}

public class KlasorServis(AppDbContext db) : IKlasorServis
{
    public static readonly string[] Renkler = ["mor", "pembe", "sari", "mavi", "yesil", "turuncu"];

    public async Task<List<KlasorDto>> ListeleAsync(Guid kullaniciId, KlasorTuru tur)
    {
        var klasorler = await db.Set<Klasor>()
            .Where(k => k.KullaniciId == kullaniciId && k.Tur == tur)
            .OrderBy(k => k.Ad)
            .AsNoTracking()
            .ToListAsync();

        var ids = klasorler.Select(k => k.Id).ToList();
        Dictionary<Guid, int> sayilar = tur == KlasorTuru.Soru
            ? await db.Set<Soru.Soru>()
                .Where(s => s.KlasorId != null && ids.Contains(s.KlasorId.Value) && s.SilinmeTarihi == null)
                .GroupBy(s => s.KlasorId!.Value)
                .Select(g => new { g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Sayi)
            : await db.Set<Not.Not>()
                .Where(n => n.KlasorId != null && ids.Contains(n.KlasorId.Value))
                .GroupBy(n => n.KlasorId!.Value)
                .Select(g => new { g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Sayi);

        return klasorler.Select(k => ToDto(k, sayilar.GetValueOrDefault(k.Id))).ToList();
    }

    public async Task<KlasorDto?> EkleAsync(KlasorKaydetDto dto)
    {
        var ad = dto.Ad.Trim();
        if (await AdVarMiAsync(dto.KullaniciId, dto.Tur, ad, null))
            return null;

        var klasor = new Klasor { KullaniciId = dto.KullaniciId, Tur = dto.Tur, Ad = ad, Renk = Renk(dto.Renk) };
        db.Set<Klasor>().Add(klasor);
        await db.SaveChangesAsync();
        return ToDto(klasor, 0);
    }

    public async Task<(KlasorDto? Klasor, string? Hata)> GuncelleAsync(Guid id, KlasorKaydetDto dto)
    {
        var klasor = await db.Set<Klasor>().FirstOrDefaultAsync(k => k.Id == id && k.KullaniciId == dto.KullaniciId);
        if (klasor == null)
            return (null, null);

        var ad = dto.Ad.Trim();
        if (await AdVarMiAsync(dto.KullaniciId, klasor.Tur, ad, id))
            return (null, "Bu isimde bir klasör zaten var.");

        klasor.Ad = ad;
        klasor.Renk = Renk(dto.Renk);
        klasor.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (ToDto(klasor, 0), null);
    }

    public async Task<bool> SilAsync(Guid id, Guid kullaniciId)
    {
        var klasor = await db.Set<Klasor>().FirstOrDefaultAsync(k => k.Id == id && k.KullaniciId == kullaniciId);
        if (klasor == null)
            return false;

        // FK "SetNull": icindeki soru/notlar silinmez, klasorsuz kalir
        db.Set<Klasor>().Remove(klasor);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> GecerliMiAsync(Guid? klasorId, Guid kullaniciId, KlasorTuru tur)
        => klasorId == null
           || await db.Set<Klasor>().AnyAsync(k => k.Id == klasorId && k.KullaniciId == kullaniciId && k.Tur == tur);

    private Task<bool> AdVarMiAsync(Guid kullaniciId, KlasorTuru tur, string ad, Guid? haricId)
        => db.Set<Klasor>().AnyAsync(k => k.KullaniciId == kullaniciId && k.Tur == tur
                                         && k.Ad.ToLower() == ad.ToLower() && k.Id != haricId);

    private static string Renk(string? renk) => renk != null && Renkler.Contains(renk) ? renk : "mor";

    private static KlasorDto ToDto(Klasor k, int sayi) => new(k.Id, k.Tur, k.Ad, k.Renk, sayi);
}

/// <summary>Endpoint'ler: GET/POST /api/klasorler, PUT/DELETE /api/klasorler/{id}</summary>
[ApiController]
[Route("api/klasorler")]
public class KlasorController(IKlasorServis servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId, [FromQuery] KlasorTuru tur)
        => Ok(await servis.ListeleAsync(kullaniciId, tur));

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] KlasorKaydetDto dto)
    {
        var klasor = await servis.EkleAsync(dto);
        return klasor == null
            ? Conflict(new { mesaj = "Bu isimde bir klasör zaten var." })
            : StatusCode(StatusCodes.Status201Created, klasor);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Guncelle(Guid id, [FromBody] KlasorKaydetDto dto)
    {
        var (klasor, hata) = await servis.GuncelleAsync(id, dto);
        if (hata != null) return Conflict(new { mesaj = hata });
        return klasor == null ? NotFound(new { mesaj = "Klasör bulunamadı." }) : Ok(klasor);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Sil(Guid id, [FromQuery] Guid kullaniciId)
        => await servis.SilAsync(id, kullaniciId) ? NoContent() : NotFound(new { mesaj = "Klasör bulunamadı." });
}

public static class KlasorFeatureExtensions
{
    public static IServiceCollection AddKlasorFeature(this IServiceCollection services)
    {
        services.AddScoped<IKlasorServis, KlasorServis>();
        return services;
    }
}
