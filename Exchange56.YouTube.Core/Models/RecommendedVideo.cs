namespace Exchange56.YouTube.Core.Models;

/// <summary>
/// Represents a curated YouTube video recommendation with personal metadata
/// </summary>
public class RecommendedVideo
{
    /// <summary>
    /// Unique identifier for this recommendation (Cosmos DB id)
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// YouTube video ID for embedding
    /// </summary>
    public string VideoId { get; set; } = string.Empty;

    /// <summary>
    /// YouTube video title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Curator notes explaining why this video is recommended
    /// </summary>
    public string CuratorNotes { get; set; } = string.Empty;

    /// <summary>
    /// Information about the video from the provider (e.g., YouTube description when imported)
    /// This field is populated automatically from the provider and separate from curator notes
    /// </summary>
    public string VideoInfo { get; set; } = string.Empty;

    /// <summary>
    /// Array of topic tags (e.g., "Blazor", ".NET 10", "WebAssembly")
    /// </summary>
    public string[] Topics { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Duration of video in minutes
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// When this recommendation was added
    /// </summary>
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Personal rating out of 5 stars
    /// </summary>
    public int MyRating { get; set; }

    /// <summary>
    /// Playlist this video belongs to. Kept for DTO/UI convenience even though
    /// the video is now embedded inside the parent <see cref="VideoPlaylist"/>
    /// document and shares its partition key.
    /// </summary>
    public string PlaylistId { get; set; } = string.Empty;

    /// <summary>
    /// Display order within the playlist for curated ordering (null = not curated)
    /// Videos with a value sort before those without
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// Highlights this video as featured/highlighted in the list
    /// </summary>
    public bool Featured { get; set; }
}
