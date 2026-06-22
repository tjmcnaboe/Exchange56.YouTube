using Exchange56.YouTube.Common.Constants;
using Exchange56.YouTube.Common.Interfaces;

namespace Exchange56.YouTube.Core.Services.PartitionKeyResolvers;

/// <summary>
/// Default implementation of IPartitionKeyResolver that returns the static
/// partition key constant for YouTube playlists.
/// </summary>
public class DefaultPartitionKeyResolver : IPartitionKeyResolver
{
    /// <summary>
    /// Resolves the partition key to the static YouTube playlist constant.
    /// </summary>
    /// <returns>The static partition key for video playlists.</returns>
    public string ResolvePartitionKey()
    {
        return CosmosConstants.PlaylistPartitionKey;
    }
}
