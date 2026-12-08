using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Soru.Dtos;

public class SecenekEkleDto
{
    [Required(ErrorMessage = "Seçenek metni zorunludur.")]
    [StringLength(500, ErrorMessage = "Seçenek en fazla 500 karakter olabilir.")]
    public string Metin { get; set; } = string.Empty;

    public bool DogruMu { get; set; }
}
