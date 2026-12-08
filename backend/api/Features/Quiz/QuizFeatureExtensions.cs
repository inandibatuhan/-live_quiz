namespace live_quiz.Features.Quiz;

/// <summary>Program.cs'e tek satir: builder.Services.AddQuizFeature();</summary>
public static class QuizFeatureExtensions
{
    public static IServiceCollection AddQuizFeature(this IServiceCollection services)
    {
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizServis, QuizServis>();
        return services;
    }
}
