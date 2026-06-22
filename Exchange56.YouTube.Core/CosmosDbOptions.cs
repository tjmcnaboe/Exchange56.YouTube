namespace Exchange56.YouTube.Core;

/// <summary>
/// Configuration options for Cosmos DB
/// </summary>
public class CosmosDbOptions
{
    /// <summary>
    /// The name of the container for video playlists
    /// </summary>
    public string VideoPlaylistsContainerName { get; set; } = "VideoPlaylists";
}
