using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for read-only video operations
/// Used by WASM client applications that only need to view videos
/// </summary>
public interface IVideoServiceReadOnly
{
    /// <summary>
    /// Get all videos in a playlist
    /// </summary>
    Task<List<VideoDto>> GetVideosByPlaylistAsync(string playlistId);

    /// <summary>
    /// Get a single video by ID
    /// </summary>
    Task<VideoDto?> GetVideoByIdAsync(string videoId, string playlistId);

    /// <summary>
    /// Search videos by title or notes
    /// </summary>
    Task<List<VideoDto>> SearchVideosAsync(string playlistId, string searchTerm);

    /// <summary>
    /// Filter videos by topic
    /// </summary>
    Task<List<VideoDto>> FilterByTopicAsync(string playlistId, string topic);
}
