namespace Exchange56.YouTube.Common.DTOs;

/// <summary>
/// Data Transfer Object for VideoPlaylist - used for API responses and requests.
/// Carries the embedded video collection so clients receive the entire playlist
/// in a single response (mirroring the Cosmos point-read on the server).
/// </summary>
public class PlaylistDto
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string PlaylistId { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime LastModified { get; set; }

    public List<VideoDto> Videos { get; set; } = new();

    public int VideoCount => Videos.Count;
}
