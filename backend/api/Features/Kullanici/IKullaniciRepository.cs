namespace live_quiz.Features.Kullanici;

/// <summary>Veritabani erisimi. Is kurali YAZILMAZ, sadece sorgu/kayit islemleri.</summary>
public interface IKullaniciRepository
{
    Task<bool> EmailVarMiAsync(string email);
    Task EkleAsync(KullaniciGirisi kullanici);
    Task<KullaniciGirisi?> EmailIleGetirAsync(string email);
    Task<KullaniciGirisi?> IdIleGetirAsync(Guid id);

    // Sifre sifirlama
    Task SifirlamaEkleAsync(SifreSifirlama sifirlama);
    Task<SifreSifirlama?> SifirlamaGetirAsync(string tokenHash);

    /// <summary>Takip edilen entity'lerdeki degisiklikleri kaydeder.</summary>
    Task KaydetAsync();
}
