namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Resolves the partition key for Cosmos DB operations.
/// This abstraction enables dynamic partition key strategies, such as multi-tenant
/// scenarios where the partition key can vary based on tenant context.
/// </summary>
public interface IPartitionKeyResolver
{
    /// <summary>
    /// Resolves the partition key to be used for Cosmos DB operations.
    /// </summary>
    /// <returns>The partition key string to use in database queries.</returns>
    string ResolvePartitionKey();
}
