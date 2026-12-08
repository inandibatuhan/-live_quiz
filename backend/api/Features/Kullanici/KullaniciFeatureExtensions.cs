using Microsoft.AspNetCore.Identity;

namespace live_quiz.Features.Kullanici;

/// <summary>
/// Bu feature'in DI kayitlari. Program.cs'e sadece
/// builder.Services.AddKullaniciFeature(); satiri eklenir.
/// Yeni feature'larda ayni deseni kullanin.
/// </summary>
public static class KullaniciFeatureExtensions
{
    public static IServiceCollection AddKullaniciFeature(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<KullaniciGirisi>, PasswordHasher<KullaniciGirisi>>();
        services.AddScoped<IKullaniciRepository, KullaniciRepository>();
        services.AddScoped<IKullaniciServis, KullaniciServis>();
        return services;
    }
}
