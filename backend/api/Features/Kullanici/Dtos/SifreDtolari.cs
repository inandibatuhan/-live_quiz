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
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kod zorunludur.")]
    [RegularExpression(@"^\s*\d{6}\s*$", ErrorMessage = "Kod 6 haneli olmalıdır.")]
    public string Kod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [StringLength(100)]
    public string YeniSifre { get; set; } = string.Empty;
}

/// <summary>Hesabin var olup olmadigi belli olmasin diye mesaj her durumda aynidir.</summary>
public record SifremiUnuttumSonucu(string Mesaj);

public record SifreYenileSonucu(bool Basarili, string Mesaj);
