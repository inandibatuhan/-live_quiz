namespace live_quiz.Features.Oturum;

/// <summary>Program.cs'e tek satir: builder.Services.AddOturumFeature();</summary>
public static class OturumFeatureExtensions
{
    public static IServiceCollection AddOturumFeature(this IServiceCollection services)
    {
        services.AddScoped<IOturumRepository, OturumRepository>();
        services.AddScoped<IOturumServis, OturumServis>();
        return services;
    }
}
