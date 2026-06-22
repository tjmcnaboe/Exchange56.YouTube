using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for read-only playlist operations
/// </summary>
public interface IPlaylistReaderService
{
    /// <summary>
    /// Get all playlists
    /// </summary>
    Task<List<PlaylistDto>> GetAllPlaylistsAsync();

    /// <summary>
    /// Get a specific playlist by ID
    /// </summary>
    Task<PlaylistDto?> GetPlaylistAsync(string playlistId);

    /// <summary>
    /// Check if a playlist exists by ID
    /// </summary>
    Task<bool> PlaylistExistsAsync(string playlistId);

    /// <summary>
    /// Check if a playlist name already exists
    /// </summary>
    Task<bool> PlaylistNameExistsAsync(string title);
}
