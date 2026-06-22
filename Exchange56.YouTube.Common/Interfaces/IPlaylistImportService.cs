using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for importing playlists from YouTube
/// </summary>
public interface IPlaylistImportService
{
    /// <summary>
    /// Import videos from a YouTube playlist using the playlist URL or ID
    /// </summary>
    /// <param name="youtubePlaylistUrl">The YouTube playlist URL (e.g., https://www.youtube.com/playlist?list=PLxxxxx) or just the playlist ID</param>
    /// <param name="targetPlaylistId">The ID of the target playlist in the system where videos will be imported</param>
    /// <returns>List of successfully imported videos</returns>
    Task<List<VideoDto>> ImportPlaylistAsync(string youtubePlaylistUrl, string targetPlaylistId);

    /// <summary>
    /// Get playlist metadata from YouTube (title, description, item count)
    /// </summary>
    /// <param name="youtubePlaylistUrl">The YouTube playlist URL or ID</param>
    /// <returns>Playlist metadata</returns>
    Task<PlaylistMetadata> GetPlaylistMetadataAsync(string youtubePlaylistUrl);

    /// <summary>
    /// Get all videos from a YouTube playlist
    /// </summary>
    /// <param name="youtubePlaylistUrl">The YouTube playlist URL or ID</param>
    /// <returns>List of video information from YouTube</returns>
    Task<List<YouTubeVideoInfo>> GetPlaylistVideosAsync(string youtubePlaylistUrl);

    /// <summary>
    /// Validate if a YouTube playlist URL or ID is valid and accessible
    /// </summary>
    /// <param name="youtubePlaylistUrl">The YouTube playlist URL or ID</param>
    /// <returns>True if valid and accessible, false otherwise</returns>
    Task<bool> ValidatePlaylistAsync(string youtubePlaylistUrl);
}

/// <summary>
/// Metadata for a YouTube playlist
/// </summary>
public class PlaylistMetadata
{
    public string PlaylistId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public DateTime PublishedAt { get; set; }
    public string ChannelTitle { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
}

/// <summary>
/// Information about a video from YouTube
/// </summary>
public class YouTubeVideoInfo
{
    public string VideoId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? DurationSeconds { get; set; }
    public DateTime PublishedAt { get; set; }
    public string ChannelTitle { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int ViewCount { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
}
