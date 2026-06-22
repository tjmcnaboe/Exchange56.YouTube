using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for playlist management operations
/// </summary>
public interface IPlaylistService : IPlaylistServiceReadOnly
{
    /// <summary>
    /// Create a new playlist
    /// </summary>
    Task<PlaylistDto> CreatePlaylistAsync(CreatePlaylistRequest request);

    /// <summary>
    /// Update an existing playlist
    /// </summary>
    Task<PlaylistDto> UpdatePlaylistAsync(string playlistId, UpdatePlaylistRequest request);

    /// <summary>
    /// Delete a playlist
    /// </summary>
    Task DeletePlaylistAsync(string playlistId);
}

/// <summary>
/// Request model for creating a new playlist
/// </summary>
public class CreatePlaylistRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PlaylistId { get; set; } // Optional: YouTube playlist ID for reference
}

/// <summary>
/// Request model for updating a playlist
/// </summary>
public class UpdatePlaylistRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
}
