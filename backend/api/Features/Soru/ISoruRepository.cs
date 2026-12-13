namespace live_quiz.Features.Soru;

/// <summary>Soru Deposu satiri: soru + ait oldugu quizin bilgisi.</summary>
public record SoruDeposuKaydi(Soru Soru, Guid QuizId, string QuizBaslik);

/// <summary>Veritabani erisimi. Is kurali YAZILMAZ, sadece sorgu/kayit islemleri.</summary>
public interface ISoruRepository
{
    /// <summary>Soruyu secenekleriyle birlikte tek SaveChanges ile kaydeder.</summary>
    Task EkleAsync(Soru soru);

    /// <summary>Quizdeki en buyuk soru sirasi; hic soru yoksa 0.</summary>
    Task<int> EnBuyukSiraAsync(Guid quizId);

    Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId);

    /// <summary>Silinmemis soruyu secenekleriyle getirir (degisiklik takibi acik).</summary>
    Task<Soru?> GetirAsync(Guid quizId, Guid soruId);

    /// <summary>Id ile soru getirir (quiz fark etmeksizin), secenekleriyle.</summary>
    Task<Soru?> IdIleGetirAsync(Guid soruId);

    /// <summary>Kullanicinin tum quizlerindeki silinmemis sorular (Soru Deposu).</summary>
    Task<List<SoruDeposuKaydi>> KullaniciyaGoreListeleAsync(Guid kullaniciId, string? ara);

    Task SecenekSilAsync(Secenek secenek);

    /// <summary>Takip edilen entity'lerdeki degisiklikleri kaydeder.</summary>
    Task KaydetAsync();
}
