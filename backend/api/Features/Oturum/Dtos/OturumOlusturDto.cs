using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum.Dtos;

public class OturumOlusturDto
{
    public Guid QuizId { get; set; }
    public Guid HostKullaniciId { get; set; }

    [EnumDataType(typeof(PuanlamaTuru), ErrorMessage = "Geçersiz puanlama türü.")]
    public PuanlamaTuru PuanlamaTuru { get; set; } = PuanlamaTuru.Statik;

    [EnumDataType(typeof(IlerlemeTuru), ErrorMessage = "Geçersiz ilerleme türü.")]
    public IlerlemeTuru IlerlemeTuru { get; set; } = IlerlemeTuru.Manuel;
}
