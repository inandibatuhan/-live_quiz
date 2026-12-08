using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Kullanici.Dtos;

/// <summary>Giris istegi (istemciden gelen e-posta ve sifre).</summary>
public class GirisDto
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Sifre { get; set; } = string.Empty;
}
