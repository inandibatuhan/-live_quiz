using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.OrnekTablo.Dtos;

/// <summary>Mevcut kaydı güncellerken istemciden beklenen model.</summary>
public class OrnekTabloGuncelleDto
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Aciklama { get; set; }

    public bool AktifMi { get; set; }
}
