using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oyun;

public class OyunRepository(AppDbContext db) : IOyunRepository
{
    public Task<Oturum.Oturum?> DetayliGetirAsync(Guid oturumId)
        => db.Set<Oturum.Oturum>()
            .Include(o => o.Quiz!)
                // Sadece silinmemis sorular, quizdeki sirasiyla
                .ThenInclude(q => q.Sorular.Where(s => s.SilinmeTarihi == null).OrderBy(s => s.Sira))
                .ThenInclude(s => s.Secenekler)
            .Include(o => o.Katilimcilar)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == oturumId && o.SilinmeTarihi == null);

    public async Task OturumSorusuEkleAsync(OturumSorusu oturumSorusu)
        => await db.Set<OturumSorusu>().AddAsync(oturumSorusu);

    public Task<OturumSorusu?> AktifSoruyuGetirAsync(Guid oturumId)
        => db.Set<OturumSorusu>()
            .Include(os => os.Soru!).ThenInclude(s => s.Secenekler)
            .Include(os => os.Cevaplar)
            .Where(os => os.OturumId == oturumId && os.BitisZamani == null)
            .OrderByDescending(os => os.Sira)
            .FirstOrDefaultAsync();

    public Task<bool> CevapVerdiMiAsync(Guid oturumSorusuId, Guid katilimciId)
        => db.Set<OturumCevabi>().AnyAsync(c => c.OturumSorusuId == oturumSorusuId && c.OturumKatilimcisiId == katilimciId);

    public async Task CevapEkleAsync(OturumCevabi cevap)
        => await db.Set<OturumCevabi>().AddAsync(cevap);

    public Task<List<OturumSorusu>> OturumSorulariniCevaplarlaGetirAsync(Guid oturumId)
        => db.Set<OturumSorusu>()
            .Include(os => os.Soru!).ThenInclude(s => s.Secenekler)
            .Include(os => os.Cevaplar)
            .Where(os => os.OturumId == oturumId)
            .OrderBy(os => os.Sira)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();

    public Task KaydetAsync() => db.SaveChangesAsync();
}
