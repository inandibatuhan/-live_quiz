namespace live_quiz.Features.Quiz;

/// <summary>Veritabani erisimi. Is kurali YAZILMAZ, sadece sorgu/kayit islemleri.</summary>
public interface IQuizRepository
{
    Task EkleAsync(Quiz quiz);
    Task<List<Quiz>> KullaniciyaGoreListeleAsync(Guid kullaniciId);
    Task<Quiz?> SorularlaGetirAsync(Guid quizId);
    Task<bool> VarMiAsync(Guid quizId);
    Task<bool> KullaniciVarMiAsync(Guid kullaniciId);
}
