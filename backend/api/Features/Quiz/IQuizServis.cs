using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public interface IQuizServis
{
    /// <summary>Kullanici yoksa null doner.</summary>
    Task<QuizDto?> EkleAsync(QuizEkleDto dto);
    Task<List<QuizDto>> ListeleAsync(Guid kullaniciId);
    Task<QuizDetayDto?> DetayGetirAsync(Guid quizId);
}
