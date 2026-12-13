using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Kullanici;

public class KullaniciRepository(AppDbContext db) : IKullaniciRepository
{
    public Task<bool> EmailVarMiAsync(string email)
        => db.Set<KullaniciGirisi>().AnyAsync(k => k.Email == email);

    public async Task EkleAsync(KullaniciGirisi kullanici)
    {
        db.Set<KullaniciGirisi>().Add(kullanici);
        await db.SaveChangesAsync();
    }

    public Task<KullaniciGirisi?> EmailIleGetirAsync(string email)
        => db.Set<KullaniciGirisi>().FirstOrDefaultAsync(k => k.Email == email);

    public Task<KullaniciGirisi?> IdIleGetirAsync(Guid id)
        => db.Set<KullaniciGirisi>().FirstOrDefaultAsync(k => k.Id == id);

    public async Task SifirlamaEkleAsync(SifreSifirlama sifirlama)
    {
        db.Set<SifreSifirlama>().Add(sifirlama);
        await db.SaveChangesAsync();
    }

    public Task<SifreSifirlama?> SonSifirlamaGetirAsync(Guid kullaniciId)
        => db.Set<SifreSifirlama>()
            .Where(s => s.KullaniciId == kullaniciId)
            .OrderByDescending(s => s.OlusturulmaTarihi)
            .FirstOrDefaultAsync();

    public Task KaydetAsync() => db.SaveChangesAsync();
}
