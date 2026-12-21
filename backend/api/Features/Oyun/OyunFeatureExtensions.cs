namespace live_quiz.Features.Oyun;

/// <summary>Program.cs'e tek satir: builder.Services.AddOyunFeature();</summary>
public static class OyunFeatureExtensions
{
    public static IServiceCollection AddOyunFeature(this IServiceCollection services)
    {
        services.AddScoped<IOyunRepository, OyunRepository>();
        services.AddScoped<IOyunServis, OyunServis>();
        return services;
    }
}
