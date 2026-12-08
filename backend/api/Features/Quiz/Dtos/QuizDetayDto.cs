using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Quiz.Dtos;

/// <summary>Quiz detay ekrani: quiz bilgileri + sirali sorular ve secenekleri.</summary>
public record QuizDetayDto(
    Guid Id,
    Guid KullaniciId,
    string Baslik,
    string? Aciklama,
    PuanlamaTuru VarsayilanPuanlamaTuru,
    int VarsayilanSureSaniye,
    DateTime OlusturulmaTarihi,
    List<SoruDto> Sorular
);
