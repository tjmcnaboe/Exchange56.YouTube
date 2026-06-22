using Microsoft.EntityFrameworkCore;
using Exchange56.YouTube.Core.Models;
using Exchange56.YouTube.Common.Constants;

namespace Exchange56.YouTube.Core;

/// <summary>
/// EF Core DbContext for YouTube recommendations using Cosmos DB.
/// <see cref="RecommendedVideo"/> is embedded as an owned collection inside
/// <see cref="VideoPlaylist"/> so a single point read returns the playlist
/// and every video it contains.
/// </summary>
public class YouTubeDbContext : DbContext
{
    private readonly CosmosDbOptions _cosmosOptions;

    public YouTubeDbContext(DbContextOptions<YouTubeDbContext> options, CosmosDbOptions cosmosOptions) 
        : base(options)
    {
        _cosmosOptions = cosmosOptions;
    }

    /// <summary>
    /// Video playlists dataset. Each document embeds its recommended videos.
    /// </summary>
    public DbSet<VideoPlaylist> VideoPlaylists { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure VideoPlaylist as the Cosmos document root
        modelBuilder.Entity<VideoPlaylist>(playlist =>
        {
            playlist.ToContainer(_cosmosOptions.VideoPlaylistsContainerName);

            playlist.HasKey(p => p.Id);

            playlist.Property(p => p.Id)
                .ValueGeneratedNever();

            // Partition by static partition key "youtubeplaylist"
            // This enables point reads on (id, partitionKey) and queries without cross-partition scans
            playlist.HasPartitionKey(p => p.PartitionKey);

            // PartitionKey is a computed property returning the static constant
            // It will be stored as a property in the Cosmos document
            playlist.Property(p => p.PartitionKey)
                .IsRequired();

            // Optimistic concurrency via Cosmos ETag
            playlist.Property(p => p.ETag)
                .IsETagConcurrency();

            // Embed RecommendedVideo as a nested array in the same document
            playlist.OwnsMany(p => p.Videos, videos =>
            {
                videos.ToJsonProperty("videos");
                videos.HasKey(v => v.Id);
                videos.Property(v => v.Id).ValueGeneratedNever();
            });
        });

        // Add sample data (optional)
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Add seed data here if needed
        // This will be useful for testing
    }
}
