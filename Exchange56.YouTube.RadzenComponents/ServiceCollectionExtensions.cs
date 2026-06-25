using Exchange56.YouTube.RadzenComponents.Services;
using Exchange56.YouTube.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Exchange56.YouTube.RadzenComponents;

/// <summary>
/// Extension methods for registering Exchange56.YouTube services in Blazor WASM applications
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds HTTP client-based read-only video and playlist services for WASM applications
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="apiBaseUrl">The base URL for the API server (e.g., "https://localhost:7163")</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddRadzenYouTubeServices(
        this IServiceCollection services,
        string apiBaseUrl)
    {
        // Register HttpClient with the specified base URL
        services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

        // Register read-only services for WASM
        services.AddScoped<IVideoServiceReadOnly, HttpClientVideoService>();
        services.AddScoped<IPlaylistServiceReadOnly, HttpClientPlaylistService>();

        return services;
    }
}
