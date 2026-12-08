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
}
