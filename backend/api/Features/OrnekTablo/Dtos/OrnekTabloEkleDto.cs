using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.OrnekTablo.Dtos;

/// <summary>Yeni kayıt eklerken istemciden (React vb.) beklenen model.</summary>
public class OrnekTabloEkleDto
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Aciklama { get; set; }

    public bool AktifMi { get; set; } = true;
}
