using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace live_quiz.Common.Eposta;

/// <summary>
/// appsettings "Eposta" bolumu. Gelistirmede Mailpit (localhost:1025, sifresiz) kullanilir;
/// gercek gonderim icin (ornegin Gmail) bilgileri appsettings.Local.json'a yazin (git'e eklenmez).
/// </summary>
public class EpostaAyarlari
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    /// <summary>Yok | StartTls | Ssl</summary>
    public string GuvenliBaglanti { get; set; } = "Yok";
    public string? Kullanici { get; set; }
    public string? Sifre { get; set; }
    public string GonderenAdres { get; set; } = "no-reply@livequiz.local";
    public string GonderenAd { get; set; } = "Live Quiz";
}

public interface IEpostaServis
{
    /// <summary>Gonderim basarisiz olursa istisna firlatir.</summary>
    Task GonderAsync(string aliciAdres, string aliciAd, string konu, string htmlGovde, string duzMetin);
}

public class SmtpEpostaServis(IOptions<EpostaAyarlari> secenekler) : IEpostaServis
{
    public async Task GonderAsync(string aliciAdres, string aliciAd, string konu, string htmlGovde, string duzMetin)
    {
        var ayar = secenekler.Value;
        var mesaj = new MimeMessage();
        mesaj.From.Add(new MailboxAddress(ayar.GonderenAd, ayar.GonderenAdres));
        mesaj.To.Add(new MailboxAddress(aliciAd, aliciAdres));
        mesaj.Subject = konu;
        mesaj.Body = new BodyBuilder { HtmlBody = htmlGovde, TextBody = duzMetin }.ToMessageBody();

        var guvenlik = ayar.GuvenliBaglanti switch
        {
            "StartTls" => SecureSocketOptions.StartTls,
            "Ssl" => SecureSocketOptions.SslOnConnect,
            _ => SecureSocketOptions.None
        };

        using var istemci = new SmtpClient { Timeout = 15000 };
        await istemci.ConnectAsync(ayar.Host, ayar.Port, guvenlik);
        if (!string.IsNullOrEmpty(ayar.Kullanici))
            await istemci.AuthenticateAsync(ayar.Kullanici, ayar.Sifre ?? string.Empty);
        await istemci.SendAsync(new SendRequest(mesaj));
        await istemci.DisconnectAsync(true);
    }
}

public static class EpostaExtensions
{
    public static IServiceCollection AddEposta(this IServiceCollection services, IConfiguration ayarlar)
    {
        services.Configure<EpostaAyarlari>(ayarlar.GetSection("Eposta"));
        services.AddScoped<IEpostaServis, SmtpEpostaServis>();
        return services;
    }
}
