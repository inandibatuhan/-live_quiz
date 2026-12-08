using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// Veritabanı işlemlerinin (CRUD) yapıldığı katmandır.
/// İçerisinde iş mantığı olmaz, sadece Entity Framework sorguları bulunur.
/// </summary>
public class OrnekTabloRepository(AppDbContext db) : IOrnekTabloRepository
{
    public async Task EkleAsync(OrnekTablo entity)
    {
        db.Set<OrnekTablo>().Add(entity);
        await db.SaveChangesAsync();
    }

    public Task<List<OrnekTablo>> ListeleAsync()
    {
        return db.Set<OrnekTablo>()
            .OrderByDescending(x => x.OlusturulmaTarihi)
            .ToListAsync();
    }

    public Task<OrnekTablo?> GetirByIdAsync(Guid id)
    {
        return db.Set<OrnekTablo>().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task GuncelleAsync(OrnekTablo entity)
    {
        entity.GuncellenmeTarihi = DateTime.UtcNow;
        db.Set<OrnekTablo>().Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task SilAsync(OrnekTablo entity)
    {
        db.Set<OrnekTablo>().Remove(entity);
        await db.SaveChangesAsync();
    }
}
