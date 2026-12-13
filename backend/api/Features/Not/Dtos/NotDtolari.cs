using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Not.Dtos;

public class NotMaddeKaydetDto
{
    [StringLength(500, ErrorMessage = "Madde en fazla 500 karakter olabilir.")]
    public string Metin { get; set; } = string.Empty;
    public bool Tamamlandi { get; set; }
}

public class NotKaydetDto
{
    [Required(ErrorMessage = "Kullanıcı zorunludur.")]
    public Guid KullaniciId { get; set; }

    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string? Baslik { get; set; }

    /// <summary>Duz metin. Madde listesi varsa bos olabilir.</summary>
    [StringLength(5000, ErrorMessage = "Not en fazla 5000 karakter olabilir.")]
    public string? Icerik { get; set; }

    public string? Renk { get; set; }
    public bool Sabitlendi { get; set; }
    public Guid? KlasorId { get; set; }

    [MaxLength(100, ErrorMessage = "Bir notta en fazla 100 madde olabilir.")]
    public List<NotMaddeKaydetDto>? Maddeler { get; set; }
}

public class MaddeIsaretleDto
{
    public Guid KullaniciId { get; set; }
    public bool Tamamlandi { get; set; }
}

public record NotMaddeDto(Guid Id, string Metin, bool Tamamlandi, int Sira);

public record NotDto(Guid Id, string Baslik, string Icerik, string Renk, bool Sabitlendi,
    Guid? KlasorId, List<NotMaddeDto> Maddeler, DateTime OlusturulmaTarihi, DateTime? GuncellenmeTarihi);

/// <summary>Servis sonucu: Hata doluysa 400, Not ve Hata bossa 404.</summary>
public record NotSonucu(NotDto? Not, string? Hata = null);
