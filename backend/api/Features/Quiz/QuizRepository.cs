using live_quiz.Data;
using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Quiz;

public class QuizRepository(AppDbContext db) : IQuizRepository
{
    public async Task EkleAsync(Quiz quiz)
    {
        db.Set<Quiz>().Add(quiz);
        await db.SaveChangesAsync();
    }

    public Task<List<Quiz>> KullaniciyaGoreListeleAsync(Guid kullaniciId)
    {
        // Silinmemis quizler, en yeni en ustte. Soru sayisi icin silinmemis sorular da yuklenir.
        return db.Set<Quiz>()
            .Where(q => q.KullaniciId == kullaniciId && q.SilinmeTarihi == null)
            .Include(q => q.Sorular.Where(s => s.SilinmeTarihi == null))
            .OrderByDescending(q => q.OlusturulmaTarihi)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Quiz?> SorularlaGetirAsync(Guid quizId)
    {
        return db.Set<Quiz>()
            .Where(q => q.Id == quizId && q.SilinmeTarihi == null)
            .Include(q => q.Sorular.Where(s => s.SilinmeTarihi == null).OrderBy(s => s.Sira))
            .ThenInclude(s => s.Secenekler)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public Task<bool> VarMiAsync(Guid quizId)
        => db.Set<Quiz>().AnyAsync(q => q.Id == quizId && q.SilinmeTarihi == null);

    public Task<Quiz?> GetirAsync(Guid quizId)
        => db.Set<Quiz>().FirstOrDefaultAsync(q => q.Id == quizId && q.SilinmeTarihi == null);

    public Task KaydetAsync() => db.SaveChangesAsync();

    public Task<bool> KullaniciVarMiAsync(Guid kullaniciId)
        => db.Set<KullaniciGirisi>().AnyAsync(k => k.Id == kullaniciId);
}
