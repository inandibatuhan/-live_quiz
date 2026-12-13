using live_quiz.Data;
using live_quiz.Features.Klasor;
using live_quiz.Features.Not.Dtos;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Not;

public interface INotServis
{
    Task<List<NotDto>> ListeleAsync(Guid kullaniciId);
    Task<NotSonucu> EkleAsync(NotKaydetDto dto);
    Task<NotSonucu> GuncelleAsync(Guid notId, NotKaydetDto dto);
    /// <summary>Tek bir maddenin kutucugunu isaretler/kaldirir.</summary>
    Task<NotDto?> MaddeIsaretleAsync(Guid notId, Guid maddeId, MaddeIsaretleDto dto);
    Task<bool> SilAsync(Guid notId, Guid kullaniciId);
}

/// <summary>
/// Notlar basit bir CRUD oldugu icin ayri repository acilmadi; servis DbContext'i dogrudan kullanir.
/// </summary>
public class NotServis(AppDbContext db, IKlasorServis klasorServis) : INotServis
{
    public static readonly string[] Renkler = ["sari", "pembe", "mor", "mavi", "yesil"];

    public async Task<List<NotDto>> ListeleAsync(Guid kullaniciId)
    {
        var notlar = await db.Set<Not>()
            .Where(n => n.KullaniciId == kullaniciId)
            .Include(n => n.Maddeler)
            .OrderByDescending(n => n.Sabitlendi)
            .ThenByDescending(n => n.GuncellenmeTarihi ?? n.OlusturulmaTarihi)
            .AsNoTracking()
            .ToListAsync();
        return notlar.Select(ToDto).ToList();
    }

    public async Task<NotSonucu> EkleAsync(NotKaydetDto dto)
    {
        var hata = await HataAsync(dto);
        if (hata != null)
            return new NotSonucu(null, hata);

        var not = new Not { KullaniciId = dto.KullaniciId };
        Uygula(not, dto);
        db.Set<Not>().Add(not);
        MaddeleriEkle(not, dto);
        await db.SaveChangesAsync();
        return new NotSonucu(ToDto(not));
    }

    public async Task<NotSonucu> GuncelleAsync(Guid notId, NotKaydetDto dto)
    {
        var not = await db.Set<Not>().Include(n => n.Maddeler)
            .FirstOrDefaultAsync(n => n.Id == notId && n.KullaniciId == dto.KullaniciId);
        if (not == null)
            return new NotSonucu(null);

        var hata = await HataAsync(dto);
        if (hata != null)
            return new NotSonucu(null, hata);

        // Maddeler bastan yazilir (siralari ve metinleri istemciden geldigi gibi)
        db.Set<NotMadde>().RemoveRange(not.Maddeler);
        not.Maddeler.Clear();
        Uygula(not, dto);
        MaddeleriEkle(not, dto);
        not.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new NotSonucu(ToDto(not));
    }

    public async Task<NotDto?> MaddeIsaretleAsync(Guid notId, Guid maddeId, MaddeIsaretleDto dto)
    {
        var not = await db.Set<Not>().Include(n => n.Maddeler)
            .FirstOrDefaultAsync(n => n.Id == notId && n.KullaniciId == dto.KullaniciId);
        var madde = not?.Maddeler.FirstOrDefault(m => m.Id == maddeId);
        if (not == null || madde == null)
            return null;

        madde.Tamamlandi = dto.Tamamlandi;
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

    private async Task<string?> HataAsync(NotKaydetDto dto)
    {
        var doluMadde = (dto.Maddeler ?? []).Any(m => !string.IsNullOrWhiteSpace(m.Metin));
        if (string.IsNullOrWhiteSpace(dto.Icerik) && !doluMadde)
            return "Not boş olamaz: bir metin yaz veya liste maddesi ekle.";
        if (!await klasorServis.GecerliMiAsync(dto.KlasorId, dto.KullaniciId, KlasorTuru.Not))
            return "Seçilen klasör bulunamadı.";
        return null;
    }

    private static void Uygula(Not not, NotKaydetDto dto)
    {
        not.Baslik = string.IsNullOrWhiteSpace(dto.Baslik) ? "Başlıksız not" : dto.Baslik.Trim();
        not.Icerik = dto.Icerik?.Trim() ?? string.Empty;
        not.Renk = dto.Renk != null && Renkler.Contains(dto.Renk) ? dto.Renk : "sari";
        not.Sabitlendi = dto.Sabitlendi;
        not.KlasorId = dto.KlasorId;
    }

    /// <summary>
    /// Yeni maddeleri ekler. Id'ler onceden (TemelEntity) uretildigi icin EF, takip edilen bir
    /// nota eklenen maddeyi "var olan kayit" sanip UPDATE dener; bu yuzden acikca Add edilir.
    /// </summary>
    private void MaddeleriEkle(Not not, NotKaydetDto dto)
    {
        var yeniler = (dto.Maddeler ?? [])
            .Where(m => !string.IsNullOrWhiteSpace(m.Metin))
            .Select((m, i) => new NotMadde { NotId = not.Id, Metin = m.Metin.Trim(), Tamamlandi = m.Tamamlandi, Sira = i + 1 })
            .ToList();
        db.Set<NotMadde>().AddRange(yeniler);
        foreach (var m in yeniler.Where(m => !not.Maddeler.Contains(m)))
            not.Maddeler.Add(m);
    }

    private static NotDto ToDto(Not n) => new(n.Id, n.Baslik, n.Icerik, n.Renk, n.Sabitlendi, n.KlasorId,
        n.Maddeler.OrderBy(m => m.Sira).Select(m => new NotMaddeDto(m.Id, m.Metin, m.Tamamlandi, m.Sira)).ToList(),
        n.OlusturulmaTarihi, n.GuncellenmeTarihi);
}
