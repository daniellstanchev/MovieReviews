using Microsoft.Extensions.DependencyInjection;
using Data.Repositories.IRepositories;
using Data.Repositories.RepositoryBase;
using Services.IServices;
using Services.ServiceBase;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IActorRepository, ActorRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IGenreRepository, GenreRepository>();
        services.AddScoped<ISeriesRepository, SeriesRepository>();
        services.AddScoped<ISeasonRepository, SeasonRepository>();
        services.AddScoped<IEpisodeRepository, EpisodeRepository>();

        services.AddScoped<ISeriesService, SeriesService>();
        services.AddScoped<ISeasonService, SeasonService>();
        services.AddScoped<IEpisodeService, EpisodeService>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IActorService, ActorService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IGenreService, GenreService>();

        return services;
    }
}