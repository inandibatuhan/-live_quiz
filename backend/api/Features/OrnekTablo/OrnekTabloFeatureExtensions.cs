namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// Bu özelliğin servislerini ve repository'sini Dependency Injection (DI) konteynerine kaydeder.
/// Program.cs içine tek satır eklenir: builder.Services.AddOrnekTabloFeature();
/// </summary>
public static class OrnekTabloFeatureExtensions
{
    public static IServiceCollection AddOrnekTabloFeature(this IServiceCollection services)
    {
        services.AddScoped<IOrnekTabloRepository, OrnekTabloRepository>();
        services.AddScoped<IOrnekTabloServis, OrnekTabloServis>();
        return services;
    }
}
