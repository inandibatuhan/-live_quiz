using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Soru;

public class SoruRepository(AppDbContext db) : ISoruRepository
{
    public async Task EkleAsync(Soru soru)
    {
        // Secenekler navigation uzerinden eklendigi icin tek SaveChanges hepsini birlikte kaydeder
        db.Set<Soru>().Add(soru);
        await db.SaveChangesAsync();
    }

    public async Task<int> EnBuyukSiraAsync(Guid quizId)
    {
        // Silinmis sorular da sayilir: (QuizId, Sira) indeksi onlari da kapsiyor
        return await db.Set<Soru>()
            .Where(s => s.QuizId == quizId)
            .MaxAsync(s => (int?)s.Sira) ?? 0;
    }

    public Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId)
    {
        return db.Set<Soru>()
            .Where(s => s.QuizId == quizId && s.SilinmeTarihi == null)
            .Include(s => s.Secenekler)
            .OrderBy(s => s.Sira)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Soru?> GetirAsync(Guid quizId, Guid soruId)
    {
        return db.Set<Soru>()
            .Include(s => s.Secenekler)
            .FirstOrDefaultAsync(s => s.Id == soruId && s.QuizId == quizId && s.SilinmeTarihi == null);
    }

    public Task<Soru?> IdIleGetirAsync(Guid soruId)
    {
        return db.Set<Soru>()
            .Include(s => s.Secenekler)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == soruId && s.SilinmeTarihi == null);
    }

    public async Task<List<SoruDeposuKaydi>> KullaniciyaGoreListeleAsync(Guid kullaniciId, string? ara)
    {
        // Quiz entity'si "Quiz" klasorunde; namespace ile karismasin diye tam adla yaziliyor
        var sorgu =
            from s in db.Set<Soru>().Include(s => s.Secenekler)
            join q in db.Set<Quiz.Quiz>() on s.QuizId equals q.Id
            where q.KullaniciId == kullaniciId && q.SilinmeTarihi == null && s.SilinmeTarihi == null
            select new { Soru = s, QuizId = q.Id, QuizBaslik = q.Baslik, s.OlusturulmaTarihi };

        if (!string.IsNullOrWhiteSpace(ara))
        {
            var kalip = $"%{ara.Trim()}%";
            sorgu = sorgu.Where(x => EF.Functions.ILike(x.Soru.Metin, kalip) || EF.Functions.ILike(x.QuizBaslik, kalip));
        }

        var liste = await sorgu.OrderByDescending(x => x.OlusturulmaTarihi).AsNoTracking().ToListAsync();
        return liste.Select(x => new SoruDeposuKaydi(x.Soru, x.QuizId, x.QuizBaslik)).ToList();
    }

    public Task SecenekEkleAsync(Secenek secenek)
    {
        // Id onceden uretildigi icin acikca Add edilmezse EF bunu UPDATE etmeye calisir
        db.Set<Secenek>().Add(secenek);
        return Task.CompletedTask;
    }

    public Task SecenekSilAsync(Secenek secenek)
    {
        db.Set<Secenek>().Remove(secenek);
        return Task.CompletedTask;
    }

    public Task<List<Soru>> KullanicininSorulariAsync(Guid kullaniciId, IReadOnlyCollection<Guid> soruIdleri)
    {
        var sorgu =
            from s in db.Set<Soru>().Include(s => s.Secenekler)
            join q in db.Set<Quiz.Quiz>() on s.QuizId equals q.Id
            where soruIdleri.Contains(s.Id) && q.KullaniciId == kullaniciId
                  && q.SilinmeTarihi == null && s.SilinmeTarihi == null
            select s;
        return sorgu.ToListAsync();
    }

    public async Task<bool> KlasorGecerliMiAsync(Guid? klasorId, Guid? kullaniciId)
        => klasorId == null
           || await db.Set<Klasor.Klasor>().AnyAsync(k => k.Id == klasorId && k.Tur == Klasor.KlasorTuru.Soru
                                                     && (kullaniciId == null || k.KullaniciId == kullaniciId));

    public Task<Guid?> QuizSahibiAsync(Guid quizId)
        => db.Set<Quiz.Quiz>().Where(q => q.Id == quizId).Select(q => (Guid?)q.KullaniciId).FirstOrDefaultAsync();

    public Task KaydetAsync() => db.SaveChangesAsync();
}
