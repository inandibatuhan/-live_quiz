using live_quiz.Features.Quiz.Dtos;
using live_quiz.Features.Soru;

namespace live_quiz.Features.Quiz;

/// <summary>Is kurallari: quiz eklenirken kullanici var olmali; listeleme sadece o kullanicinin quizleri.</summary>
public class QuizServis(IQuizRepository repository) : IQuizServis
{
    public async Task<QuizDto?> EkleAsync(QuizEkleDto dto)
    {
        if (!await repository.KullaniciVarMiAsync(dto.KullaniciId))
            return null;

        var quiz = new Quiz
        {
            KullaniciId = dto.KullaniciId,
            Baslik = dto.Baslik.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim(),
            VarsayilanPuanlamaTuru = dto.VarsayilanPuanlamaTuru,
            VarsayilanSureSaniye = dto.VarsayilanSureSaniye
        };

        await repository.EkleAsync(quiz);
        return ToDto(quiz);
    }

    public async Task<List<QuizDto>> ListeleAsync(Guid kullaniciId)
    {
        var quizler = await repository.KullaniciyaGoreListeleAsync(kullaniciId);
        return quizler.Select(ToDto).ToList();
    }

    public async Task<QuizDetayDto?> DetayGetirAsync(Guid quizId)
    {
        var quiz = await repository.SorularlaGetirAsync(quizId);
        if (quiz == null)
            return null;

        return new QuizDetayDto(
            quiz.Id,
            quiz.KullaniciId,
            quiz.Baslik,
            quiz.Aciklama,
            quiz.VarsayilanPuanlamaTuru,
            quiz.VarsayilanSureSaniye,
            quiz.OlusturulmaTarihi,
            quiz.Sorular.OrderBy(s => s.Sira).Select(SoruServis.ToDto).ToList());
    }

    public async Task<bool> GuncelleAsync(Guid quizId, QuizGuncelleDto dto)
    {
        var quiz = await repository.GetirAsync(quizId);
        if (quiz == null)
            return false;

        quiz.Baslik = dto.Baslik.Trim();
        quiz.Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim();
        quiz.VarsayilanPuanlamaTuru = dto.VarsayilanPuanlamaTuru;
        quiz.VarsayilanSureSaniye = dto.VarsayilanSureSaniye;
        quiz.GuncellenmeTarihi = DateTime.UtcNow;
        await repository.KaydetAsync();
        return true;
    }

    public async Task<bool> SilAsync(Guid quizId)
    {
        var quiz = await repository.GetirAsync(quizId);
        if (quiz == null)
            return false;

        quiz.SilinmeTarihi = DateTime.UtcNow;
        await repository.KaydetAsync();
        return true;
    }

    private static QuizDto ToDto(Quiz q) => new(
        q.Id,
        q.Baslik,
        q.Aciklama,
        q.VarsayilanPuanlamaTuru,
        q.VarsayilanSureSaniye,
        q.Sorular.Count,
        q.OlusturulmaTarihi);
}
