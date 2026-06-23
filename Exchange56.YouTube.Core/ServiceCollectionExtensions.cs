using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Exchange56.YouTube.Core.Repositories;
using Exchange56.YouTube.Core.Seeding;
using Exchange56.YouTube.Core.Services;
using Exchange56.YouTube.Core.Services.PartitionKeyResolvers;
using Exchange56.YouTube.Common.Interfaces;

namespace Exchange56.YouTube.Core;

/// <summary>
/// Extension methods for registering YouTube services in dependency injection
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Add YouTube services to the dependency injection container
    /// </summary>
    public static IServiceCollection AddYouTubeServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configure Cosmos DB settings - load from configuration
        var connectionString = configuration.GetConnectionString("CosmosDb");
        var cosmosSection = configuration.GetSection("CosmosDb");
        var databaseName = cosmosSection["DatabaseName"] ?? "YouTubePlaylists";

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Cosmos DB connection string is missing. Please configure ConnectionStrings:CosmosDb in appsettings.json");
        }

        return AddYouTubeServices(services, connectionString, databaseName, "VideoPlaylists");
    }

    /// <summary>
    /// Add YouTube services to the dependency injection container with explicit Cosmos DB parameters
    /// </summary>
    /// <param name="services">The service collection to add services to</param>
    /// <param name="connectionString">Cosmos DB connection string</param>
    /// <param name="databaseName">Cosmos DB database name</param>
    /// <param name="videoPlaylistsContainerName">The name of the container for video playlists</param>
    public static IServiceCollection AddYouTubeServices(
        this IServiceCollection services,
        string connectionString,
        string databaseName,
        string videoPlaylistsContainerName = "VideoPlaylists")
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Cosmos DB connection string cannot be null or empty");
        }

        if (string.IsNullOrEmpty(databaseName))
        {
            throw new InvalidOperationException(
                "Cosmos DB database name cannot be null or empty");
        }

        // Register CosmosDbOptions
        services.AddSingleton(new CosmosDbOptions 
        { 
            VideoPlaylistsContainerName = videoPlaylistsContainerName 
        });

        // Register DbContext with Cosmos DB
        services.AddDbContext<YouTubeDbContext>(options =>
        {
            options.UseCosmos(connectionString, databaseName);
        });

        // Register repositories
        services.AddScoped<IVideoRepository, VideoRepository>();

        // Register services
        services.AddScoped<IVideoService, EFCoreVideoService>();
        services.AddScoped<IPlaylistImportService, YouTubePlaylistImportService>();
        services.AddScoped<IPlaylistService, PlaylistService>();

        // Register data seeder
        //services.AddScoped<YouTubeDataSeeder>();

        return services;
    }

    /// <summary>
    /// Run the curated YouTube data seeder. Safe to call on every startup —
    /// the seeder is idempotent and uses point reads to detect existing data.
    /// </summary>
    public static async Task SeedYouTubeDataAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<YouTubeDataSeeder>();
        await seeder.SeedAsync(cancellationToken);
    }

    /// <summary>
    /// Add the default partition key resolver for YouTube playlists.
    /// This should be called by the consuming application to register the partition key resolution strategy.
    /// Applications can call this method or register their own IPartitionKeyResolver implementation
    /// to support multi-tenant or custom partition key strategies.
    /// </summary>
    public static IServiceCollection AddYouTubePartitionKeyResolver(
        this IServiceCollection services)
    {
        // Only register if not already registered, allowing applications to override
        if (!services.Any(x => x.ServiceType == typeof(IPartitionKeyResolver)))
        {
            services.AddScoped<IPartitionKeyResolver, DefaultPartitionKeyResolver>();
        }

        return services;
    }
}

