using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using System.Net.Http.Json;

namespace Exchange56.YouTube.RadzenComponents.Services;

/// <summary>
/// HttpClient-based implementation of IPlaylistServiceReadOnly for WASM applications
/// Communicates with backend API to fetch read-only playlist data
/// </summary>
public class HttpClientPlaylistService : IPlaylistServiceReadOnly
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "api/playlists";

    public HttpClientPlaylistService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<PlaylistDto>> GetAllPlaylistsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<PlaylistDto>>(BaseUrl);
            return response ?? new List<PlaylistDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Failed to fetch playlists", ex);
        }
    }

    public async Task<PlaylistDto?> GetPlaylistAsync(string playlistId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<PlaylistDto?>(
                $"{BaseUrl}/{playlistId}");
            return response;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to fetch playlist {playlistId}", ex);
        }
    }

    public async Task<bool> PlaylistExistsAsync(string playlistId)
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<bool>(
                $"{BaseUrl}/{playlistId}/exists");
            return result;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<bool> PlaylistNameExistsAsync(string title)
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<bool>(
                $"{BaseUrl}/exists/name?title={Uri.EscapeDataString(title)}");
            return result;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
