using live_quiz.Data;
using live_quiz.Features.Not.Dtos;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Not;

public interface INotServis
{
    Task<List<NotDto>> ListeleAsync(Guid kullaniciId);
    Task<NotDto> EkleAsync(NotKaydetDto dto);
    /// <summary>Not yoksa veya baskasina aitse null.</summary>
    Task<NotDto?> GuncelleAsync(Guid notId, NotKaydetDto dto);
    Task<bool> SilAsync(Guid notId, Guid kullaniciId);
}

/// <summary>
/// Notlar basit bir CRUD oldugu icin ayri repository acilmadi; servis DbContext'i dogrudan kullanir.
/// </summary>
public class NotServis(AppDbContext db) : INotServis
{
    public static readonly string[] Renkler = ["sari", "pembe", "mor", "mavi", "yesil"];

    public async Task<List<NotDto>> ListeleAsync(Guid kullaniciId)
    {
        var notlar = await db.Set<Not>()
            .Where(n => n.KullaniciId == kullaniciId)
            .OrderByDescending(n => n.Sabitlendi)
            .ThenByDescending(n => n.GuncellenmeTarihi ?? n.OlusturulmaTarihi)
            .AsNoTracking()
            .ToListAsync();
        return notlar.Select(ToDto).ToList();
    }

    public async Task<NotDto> EkleAsync(NotKaydetDto dto)
    {
        var not = new Not { KullaniciId = dto.KullaniciId };
        Uygula(not, dto);
        db.Set<Not>().Add(not);
        await db.SaveChangesAsync();
        return ToDto(not);
    }

    public async Task<NotDto?> GuncelleAsync(Guid notId, NotKaydetDto dto)
    {
        var not = await db.Set<Not>().FirstOrDefaultAsync(n => n.Id == notId && n.KullaniciId == dto.KullaniciId);
        if (not == null)
            return null;

        Uygula(not, dto);
        not.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ToDto(not);
    }

    public async Task<bool> SilAsync(Guid notId, Guid kullaniciId)
    {
        var not = await db.Set<Not>().FirstOrDefaultAsync(n => n.Id == notId && n.KullaniciId == kullaniciId);
        if (not == null)
            return false;

        db.Set<Not>().Remove(not);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Uygula(Not not, NotKaydetDto dto)
    {
        not.Baslik = string.IsNullOrWhiteSpace(dto.Baslik) ? "Başlıksız not" : dto.Baslik.Trim();
        not.Icerik = dto.Icerik.Trim();
        not.Renk = dto.Renk != null && Renkler.Contains(dto.Renk) ? dto.Renk : "sari";
        not.Sabitlendi = dto.Sabitlendi;
    }

    private static NotDto ToDto(Not n) => new(n.Id, n.Baslik, n.Icerik, n.Renk, n.Sabitlendi,
        n.OlusturulmaTarihi, n.GuncellenmeTarihi);
}
