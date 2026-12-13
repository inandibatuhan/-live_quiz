using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Not.Dtos;

public class NotKaydetDto
{
    [Required(ErrorMessage = "Kullanıcı zorunludur.")]
    public Guid KullaniciId { get; set; }

    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string? Baslik { get; set; }

    [Required(ErrorMessage = "Not içeriği zorunludur.")]
    [StringLength(5000, ErrorMessage = "Not en fazla 5000 karakter olabilir.")]
    public string Icerik { get; set; } = string.Empty;

    public string? Renk { get; set; }
    public bool Sabitlendi { get; set; }
}

public record NotDto(Guid Id, string Baslik, string Icerik, string Renk, bool Sabitlendi,
    DateTime OlusturulmaTarihi, DateTime? GuncellenmeTarihi);
