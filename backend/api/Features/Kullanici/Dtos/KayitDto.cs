using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Kullanici.Dtos;

/// <summary>Kayit istegi (istemciden gelen veri).</summary>
public class KayitDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100)]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [StringLength(100)]
    public string Sifre { get; set; } = string.Empty;
}
