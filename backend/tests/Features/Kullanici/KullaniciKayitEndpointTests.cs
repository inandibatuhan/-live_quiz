using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace live_quiz.Tests.Features.Kullanici;

/// <summary>
/// ORNEK ENTEGRASYON TESTI: Gercek HTTP hattini (route + dogrulama) veritabani olmadan dener.
/// Gecersiz istekler servise ulasmadan 400 doner, bu yuzden DB gerekmez.
/// </summary>
public class KullaniciKayitEndpointTests(WebApplicationFactory<Program> fabrika)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Kayit_GecersizVeri_400Doner()
    {
        var istemci = fabrika.CreateClient();

        var cevap = await istemci.PostAsJsonAsync("/api/kullanici/kayit",
            new { ad = "", soyad = "", email = "gecersiz", sifre = "1" });

        Assert.Equal(HttpStatusCode.BadRequest, cevap.StatusCode);
    }
}
