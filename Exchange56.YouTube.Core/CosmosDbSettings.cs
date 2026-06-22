namespace Exchange56.YouTube.Core;

/// <summary>
/// Configuration settings for Cosmos DB connection
/// </summary>
public class CosmosDbSettings
{
    public string? ConnectionString { get; set; }
    public string? DatabaseName { get; set; } = "RedStripes";
    public string? AccountEndpoint { get; set; }
    public string? AccountKey { get; set; }
}
