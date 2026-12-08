using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Quiz.Dtos;

/// <summary>Yeni quiz istegi. KullaniciId, giriste donen KullaniciId'dir (JWT henuz yok).</summary>
public class QuizEkleDto
{
    [Required(ErrorMessage = "Kullanıcı zorunludur.")]
    public Guid KullaniciId { get; set; }

    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Aciklama { get; set; }

    [EnumDataType(typeof(PuanlamaTuru), ErrorMessage = "Geçersiz puanlama türü.")]
    public PuanlamaTuru VarsayilanPuanlamaTuru { get; set; } = PuanlamaTuru.Statik;

    [Range(5, 300, ErrorMessage = "Varsayılan süre 5-300 saniye arasında olmalıdır.")]
    public int VarsayilanSureSaniye { get; set; } = 20;
}
