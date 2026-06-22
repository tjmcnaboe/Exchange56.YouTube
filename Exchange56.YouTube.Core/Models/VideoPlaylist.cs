using Exchange56.YouTube.Common.Constants;

namespace Exchange56.YouTube.Core.Models;

/// <summary>
/// Represents a YouTube playlist containing curated video recommendations
/// </summary>
public class VideoPlaylist
{
    /// <summary>
    /// Unique identifier for this playlist (Cosmos DB id)
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB partition key value. Initialized to the static partition key "youtubeplaylist".
    /// All playlists share the same partition key, enabling efficient queries and point lookups.
    /// This is an init-only property — set during construction and immutable thereafter.
    /// </summary>
    public string PartitionKey { get; init; } = CosmosConstants.PlaylistPartitionKey;

    /// <summary>
    /// User-friendly name for this playlist
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// YouTube playlist ID for reference
    /// </summary>
    public string PlaylistId { get; set; } = string.Empty;

    /// <summary>
    /// Description of what this playlist contains
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// When this playlist was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last modified timestamp
    /// </summary>
    public DateTime LastModified { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Embedded recommended videos for this playlist.
    /// Stored as a nested array in the same Cosmos document so the playlist
    /// and all of its videos can be loaded with a single point read.
    /// </summary>
    public List<RecommendedVideo> Videos { get; set; } = new();

    /// <summary>
    /// Cosmos DB ETag used for optimistic concurrency control.
    /// </summary>
    public string? ETag { get; set; }
}
