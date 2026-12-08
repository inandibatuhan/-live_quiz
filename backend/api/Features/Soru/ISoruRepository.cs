namespace live_quiz.Features.Soru;

/// <summary>Veritabani erisimi. Is kurali YAZILMAZ, sadece sorgu/kayit islemleri.</summary>
public interface ISoruRepository
{
    /// <summary>Soruyu secenekleriyle birlikte tek SaveChanges ile kaydeder.</summary>
    Task EkleAsync(Soru soru);

    /// <summary>Quizdeki en buyuk soru sirasi; hic soru yoksa 0.</summary>
    Task<int> EnBuyukSiraAsync(Guid quizId);

    Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId);
}
