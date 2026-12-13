using live_quiz.Common;

namespace live_quiz.Features.Kullanici;

/// <summary>
/// "Sifremi unuttum" talebi. Token'in kendisi DEGIL, SHA-256 hash'i saklanir;
/// boylece veritabani sizsa bile token kullanilamaz. Tek kullanimlik ve sureli.
/// </summary>
public class SifreSifirlama : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime BitisTarihi { get; set; }
    public DateTime? KullanilmaTarihi { get; set; }
}
