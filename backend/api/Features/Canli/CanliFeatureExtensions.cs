namespace live_quiz.Features.Canli;

/// <summary>
/// Oturumda bir sey degisince (biri katildi, soru degisti, cevap geldi) ekranlara "yenile" haberi gonderir.
/// SignalR zorunlu degil (artı): ekranlar zaten 2 saniyede bir durumu sorguluyor, bu haber sadece hizlandirir.
/// </summary>
public interface ICanliBildirim
{
    Task YenileAsync(Guid oturumId);
}

public static class CanliFeatureExtensions
{
    public static IServiceCollection AddCanliFeature(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddScoped<ICanliBildirim, SignalRCanliBildirim>();
        return services;
    }

    public static WebApplication MapCanliFeature(this WebApplication app)
    {
        app.MapHub<CanliHub>("/hub/canli");
        return app;
    }
}
