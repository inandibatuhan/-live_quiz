using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oturum;

public class OturumRepository(AppDbContext db) : IOturumRepository
{
    public async Task EkleAsync(Oturum oturum)
    {
        db.Set<Oturum>().Add(oturum);
        await db.SaveChangesAsync();
    }

    public Task<bool> KatilimKoduVarMiAsync(string kod)
        => db.Set<Oturum>().AnyAsync(o => o.KatilimKodu == kod);

    public Task<Oturum?> IdIleGetirAsync(Guid oturumId)
        => db.Set<Oturum>()
            .Include(o => o.Quiz)
            .Include(o => o.Katilimcilar.OrderBy(k => k.OlusturulmaTarihi))
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == oturumId && o.SilinmeTarihi == null);

    public Task<Oturum?> KodIleGetirAsync(string katilimKodu)
        => db.Set<Oturum>()
            .Include(o => o.Katilimcilar)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.KatilimKodu == katilimKodu && o.SilinmeTarihi == null);

    public async Task KatilimciEkleAsync(OturumKatilimcisi katilimci)
    {
        db.Set<OturumKatilimcisi>().Add(katilimci);
        await db.SaveChangesAsync();
    }
}
