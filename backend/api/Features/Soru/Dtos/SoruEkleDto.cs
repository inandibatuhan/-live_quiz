using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Soru.Dtos;

/// <summary>
/// Coktan secmeli soru ekleme istegi. Sira ve SoruTuru istemciden ALINMAZ, servis atar.
/// Secenek sayisi (2-4) ve tek dogru kurali serviste kontrol edilir.
/// </summary>
public class SoruEkleDto
{
    [Required(ErrorMessage = "Soru metni zorunludur.")]
    [StringLength(4000, ErrorMessage = "Soru metni en fazla 4000 karakter olabilir.")]
    public string Metin { get; set; } = string.Empty;

    [Range(5, 300, ErrorMessage = "Süre 5-300 saniye arasında olmalıdır.")]
    public int SureSaniye { get; set; } = 20;

    [Range(1, 10000, ErrorMessage = "Puan 1-10000 arasında olmalıdır.")]
    public int Puan { get; set; } = 1000;

    /// <summary>Soru Deposu'nda saklanacagi klasor (bos = klasorsuz).</summary>
    public Guid? KlasorId { get; set; }

    [Required(ErrorMessage = "Seçenekler zorunludur.")]
    public List<SecenekEkleDto> Secenekler { get; set; } = [];
}
