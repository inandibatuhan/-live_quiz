using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Oturum.Dtos;

public class OturumaKatilDto
{
    [Required(ErrorMessage = "Katılım kodu zorunludur.")]
    public string KatilimKodu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Takma ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Takma ad en fazla 50 karakter olabilir.")]
    public string TakmaAd { get; set; } = string.Empty;

    /// <summary>Giris yapmis kullanici katiliyorsa dolu, misafirde null.</summary>
    public Guid? KullaniciId { get; set; }
}
