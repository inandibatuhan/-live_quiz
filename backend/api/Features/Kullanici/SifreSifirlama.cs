using live_quiz.Common;

namespace live_quiz.Features.Kullanici;

/// <summary>
/// "Sifremi unuttum" talebi: kullaniciya e-postayla 6 haneli kod gider.
/// Kodun kendisi DEGIL, hash'i saklanir. Kisa sureli, tek kullanimlik ve
/// deneme sayisi sinirli (kaba kuvvetle tahmin edilemesin).
/// </summary>
public class SifreSifirlama : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string KodHash { get; set; } = string.Empty;
    public DateTime BitisTarihi { get; set; }
    public DateTime? KullanilmaTarihi { get; set; }
    public int HataliDeneme { get; set; }
}
