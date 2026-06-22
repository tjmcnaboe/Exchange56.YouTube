using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for video recommendation operations
/// Implemented by both EFCoreVideoService (server-side) and HttpClientVideoService (WASM)
/// </summary>
public interface IVideoService : IVideoServiceReadOnly
{
    /// <summary>
    /// Create a new video recommendation
    /// </summary>
    Task<VideoDto> CreateVideoAsync(VideoDto videoDto);

    /// <summary>
    /// Update an existing video recommendation
    /// </summary>
    Task<VideoDto> UpdateVideoAsync(VideoDto videoDto);

    /// <summary>
    /// Delete a video recommendation
    /// </summary>
    Task DeleteVideoAsync(string videoId, string playlistId);

    /// <summary>
    /// Get all available topics in a playlist
    /// </summary>
    Task<List<string>> GetAvailableTopicsAsync(string playlistId);

    /// <summary>
    /// Get videos sorted by rating
    /// </summary>
    Task<List<VideoDto>> GetVideosSortedByRatingAsync(string playlistId, bool descending = true);

    /// <summary>
    /// Get recently added videos
    /// </summary>
    Task<List<VideoDto>> GetRecentVideosAsync(string playlistId, int count = 10);
}
