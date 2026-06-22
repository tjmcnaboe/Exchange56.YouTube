namespace Exchange56.YouTube.Common.DTOs;

/// <summary>
/// Data Transfer Object for RecommendedVideo - used for API responses and requests
/// </summary>
public class VideoDto
{
    public string Id { get; set; } = string.Empty;

    public string VideoId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string CuratorNotes { get; set; } = string.Empty;

    public string VideoInfo { get; set; } = string.Empty;

    public string[] Topics { get; set; } = Array.Empty<string>();

    public int DurationMinutes { get; set; }

    public DateTime DateAdded { get; set; }

    public int MyRating { get; set; }

    public string PlaylistId { get; set; } = string.Empty;

    public int? SortOrder { get; set; }

    public bool Featured { get; set; }
}
