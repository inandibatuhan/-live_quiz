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
    /// <summary>Kullanicinin en son kod talebi (degisiklik takibi acik).</summary>
    Task<SifreSifirlama?> SonSifirlamaGetirAsync(Guid kullaniciId);

    /// <summary>Takip edilen entity'lerdeki degisiklikleri kaydeder.</summary>
    Task KaydetAsync();
}
