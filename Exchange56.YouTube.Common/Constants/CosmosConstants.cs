namespace Exchange56.YouTube.Common.Constants;

/// <summary>
/// Constants for Cosmos DB operations and configuration.
/// </summary>
public static class CosmosConstants
{
    /// <summary>
    /// Static partition key for YouTube playlist documents.
    /// All playlist documents use this constant partition key, enabling:
    /// - Point lookups with known ID + partition key
    /// - Cross-playlist queries without cross-partition scans
    /// - Multi-type document storage without collisions (when combined with type discriminators)
    /// </summary>
    public const string PlaylistPartitionKey = "youtubeplaylist";
}
