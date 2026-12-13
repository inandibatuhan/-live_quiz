using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Kullanici.Dtos;

public class SifremiUnuttumDto
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Email { get; set; } = string.Empty;
}

public class SifreYenileDto
{
    [Required(ErrorMessage = "Bağlantı geçersiz.")]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [StringLength(100)]
    public string YeniSifre { get; set; } = string.Empty;
}

/// <summary>
/// Token sadece servisten controller'a tasinir. Controller onu e-posta yerine
/// (sunucuda e-posta altyapisi yok) yalnizca Development ortaminda cevaba ekler.
/// </summary>
public record SifremiUnuttumSonucu(string Mesaj, string? Token);

public record SifreYenileSonucu(bool Basarili, string Mesaj);
