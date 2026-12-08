using live_quiz.Common;

namespace live_quiz.Features.Kullanici;

/// <summary>Kayitli kullanici (host olabilen uye).</summary>
public class KullaniciGirisi : TemelEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Duz sifre ASLA saklanmaz; burada hash degeri tutulur.</summary>
    public string SifreHash { get; set; } = string.Empty;
}
