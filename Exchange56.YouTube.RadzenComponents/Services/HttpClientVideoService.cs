using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using System.Net.Http.Json;

namespace Exchange56.YouTube.RadzenComponents.Services;

/// <summary>
/// HttpClient-based implementation of IVideoServiceReadOnly for WASM applications
/// Communicates with backend API to fetch read-only video data
/// </summary>
public class HttpClientVideoService : IVideoServiceReadOnly
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "api/videos";

    public HttpClientVideoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        Console.WriteLine($"[HttpClientVideoService] Initialized with base address: {_httpClient.BaseAddress}");
    }

    public async Task<List<VideoDto>> GetVideosByPlaylistAsync(string playlistId)
    {
        try
        {
            if (string.IsNullOrEmpty(playlistId))
                throw new ArgumentException("Playlist ID cannot be empty");

            var url = $"{BaseUrl}/playlist/{playlistId}";
            Console.WriteLine($"[HttpClientVideoService] Requesting: {_httpClient.BaseAddress}{url}");

            var response = await _httpClient.GetFromJsonAsync<List<VideoDto>>(url);
            Console.WriteLine($"[HttpClientVideoService] Success: Returned {response?.Count ?? 0} videos");

            return response ?? new List<VideoDto>();
        }
        catch (HttpRequestException ex)
        {
            var message = $"Failed to fetch videos for playlist {playlistId}";
            if (ex.StatusCode != null)
            {
                message += $" (Status: {ex.StatusCode})";
            }
            if (ex.InnerException != null)
            {
                message += $" - {ex.InnerException.Message}";
            }
            Console.WriteLine($"[HttpClientVideoService] Error: {message}");
            throw new InvalidOperationException(message, ex);
        }
        catch (Exception ex)
        {
            var message = $"Failed to fetch videos for playlist {playlistId}: {ex.Message}";
            Console.WriteLine($"[HttpClientVideoService] Error: {message}");
            throw new InvalidOperationException(message, ex);
        }
    }

    public async Task<VideoDto?> GetVideoByIdAsync(string videoId, string playlistId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<VideoDto?>(
                $"{BaseUrl}/{videoId}?playlistId={playlistId}");
            return response;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to fetch video {videoId}", ex);
        }
    }

    public async Task<List<VideoDto>> SearchVideosAsync(string playlistId, string searchTerm)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<VideoDto>>(
                $"{BaseUrl}/search?playlistId={playlistId}&term={Uri.EscapeDataString(searchTerm)}");
            return response ?? new List<VideoDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to search videos", ex);
        }
    }

    public async Task<List<VideoDto>> FilterByTopicAsync(string playlistId, string topic)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<VideoDto>>(
                $"{BaseUrl}/filter/topic?playlistId={playlistId}&topic={Uri.EscapeDataString(topic)}");
            return response ?? new List<VideoDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to filter videos by topic", ex);
        }
    }
}
