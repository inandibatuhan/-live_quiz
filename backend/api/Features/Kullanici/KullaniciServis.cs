using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;

namespace live_quiz.Features.Kullanici;

/// <summary>Is kurallari burada: e-posta tekrar kontrolu, sifre hashleme.</summary>
public class KullaniciServis(
    IKullaniciRepository repository,
    IPasswordHasher<KullaniciGirisi> sifreHasher) : IKullaniciServis
{
    public async Task<KayitSonucu> KaydetAsync(KayitDto dto)
    {
        // E-posta buyuk/kucuk harf farki olmadan tek tutulur
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await repository.EmailVarMiAsync(email))
            return KayitSonucu.EmailKayitli();

        var kullanici = new KullaniciGirisi
        {
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Email = email
        };
        kullanici.SifreHash = sifreHasher.HashPassword(kullanici, dto.Sifre);

        await repository.EkleAsync(kullanici);
        return KayitSonucu.Tamam(kullanici.Id);
    }
}
