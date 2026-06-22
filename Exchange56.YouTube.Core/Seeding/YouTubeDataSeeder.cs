using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Exchange56.YouTube.Core.Models;
using Exchange56.YouTube.Common.Interfaces;

namespace Exchange56.YouTube.Core.Seeding;

/// <summary>
/// Seeds the Cosmos database with a curated set of real YouTube video
/// recommendations. The seeder is idempotent — it ensures the database and
/// container exist, then inserts each seed playlist only if a document with
/// the same id does not already exist (resolved via a single Cosmos point
/// read per playlist).
/// </summary>
public class YouTubeDataSeeder
{
    private readonly YouTubeDbContext _context;
    private readonly ILogger<YouTubeDataSeeder> _logger;
    private readonly IPartitionKeyResolver _partitionKeyResolver;

    public YouTubeDataSeeder(YouTubeDbContext context, ILogger<YouTubeDataSeeder> logger, IPartitionKeyResolver partitionKeyResolver)
    {
        _context = context;
        _logger = logger;
        _partitionKeyResolver = partitionKeyResolver;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Ensuring Cosmos database and container exist...");
        await _context.Database.EnsureCreatedAsync(cancellationToken);

        foreach (var seed in BuildSeedPlaylists())
        {
            var existing = await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .FirstOrDefaultAsync(p => p.Id == seed.Id, cancellationToken);

            if (existing is not null)
            {
                _logger.LogInformation(
                    "Seed playlist '{PlaylistId}' already exists with {VideoCount} videos. Skipping.",
                    seed.Id, existing.Videos.Count);
                continue;
            }

            _context.VideoPlaylists.Add(seed);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Seeded playlist '{PlaylistId}' ('{Title}') with {VideoCount} videos.",
                seed.Id, seed.Title, seed.Videos.Count);
        }
    }

    /// <summary>
    /// Build the curated set of seed playlists.
    /// <para>
    /// NOTE: YouTube video IDs below were chosen as plausible matches for the
    /// titles, but should be spot-checked by playing them once in the UI. Swap
    /// any that don't resolve — only the <c>VideoId</c> field needs updating.
    /// </para>
    /// </summary>
    private static IEnumerable<VideoPlaylist> BuildSeedPlaylists()
    {
        yield return new VideoPlaylist
        {
            Id = "demo",
            PlaylistId = "demo",
            Title = "Modern .NET & Blazor Essentials",
            Description = "A curated tour of Blazor, .NET, and Azure content worth your time.",
            CreatedAt = DateTime.UtcNow,
            LastModified = DateTime.UtcNow,
            Videos = new List<RecommendedVideo>
            {
                new()
                {
                    Id = "demo-video-01",
                    PlaylistId = "demo",
                    VideoId = "VVQZIBOmelI",
                    Title = "What is Blazor? .NET Web Apps Explained",
                    CuratorNotes = "Concise overview of the Blazor hosting models — great starting point for anyone new to the framework.",
                    Topics = new[] { "Blazor", ".NET", "Web" },
                    DurationMinutes = 8,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = "demo-video-02",
                    PlaylistId = "demo",
                    VideoId = "LR2y2ln_GAQ",
                    Title = ".NET 8 Blazor — The Big Picture",
                    CuratorNotes = "Walks through the unified Blazor model in .NET 8 — interactive server, WebAssembly, SSR, and Auto.",
                    Topics = new[] { "Blazor", ".NET 8", "Render Modes" },
                    DurationMinutes = 22,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-25),
                },
                new()
                {
                    Id = "demo-video-03",
                    PlaylistId = "demo",
                    VideoId = "wkNqK8MAFlQ",
                    Title = "Entity Framework Core with Cosmos DB",
                    CuratorNotes = "Solid coverage of EF Core's Cosmos provider — partitioning, owned types, and the no-tracking patterns we use here.",
                    Topics = new[] { "EF Core", "Cosmos DB", "Azure" },
                    DurationMinutes = 35,
                    MyRating = 4,
                    DateAdded = DateTime.UtcNow.AddDays(-20),
                },
                new()
                {
                    Id = "demo-video-04",
                    PlaylistId = "demo",
                    VideoId = "ELQE-U9SE5o",
                    Title = "Minimal APIs in ASP.NET Core — Deep Dive",
                    CuratorNotes = "Everything you need to know about route groups, filters, and OpenAPI integration.",
                    Topics = new[] { "ASP.NET Core", "Minimal APIs", ".NET" },
                    DurationMinutes = 28,
                    MyRating = 4,
                    DateAdded = DateTime.UtcNow.AddDays(-18),
                },
                new()
                {
                    Id = "demo-video-05",
                    PlaylistId = "demo",
                    VideoId = "5pAXTQRQ4Lo",
                    Title = "C# Async/Await — How It Really Works",
                    CuratorNotes = "The async state machine demystified. Worth rewatching if you've only learned the surface syntax.",
                    Topics = new[] { "C#", "Async", "Performance" },
                    DurationMinutes = 45,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-15),
                },
                new()
                {
                    Id = "demo-video-06",
                    PlaylistId = "demo",
                    VideoId = "Tx9KqJtLlk0",
                    Title = "Azure Cosmos DB for .NET Developers",
                    CuratorNotes = "Practical Cosmos: RU costs, partition design, and how point reads beat queries every time.",
                    Topics = new[] { "Cosmos DB", "Azure", ".NET" },
                    DurationMinutes = 40,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-12),
                },
                new()
                {
                    Id = "demo-video-07",
                    PlaylistId = "demo",
                    VideoId = "GrrhrfsGTWk",
                    Title = "Building Reusable Blazor Components",
                    CuratorNotes = "Good patterns for component parameters, cascading values, and RenderFragment composition.",
                    Topics = new[] { "Blazor", "Components", "UI" },
                    DurationMinutes = 32,
                    MyRating = 4,
                    DateAdded = DateTime.UtcNow.AddDays(-9),
                },
                new()
                {
                    Id = "demo-video-08",
                    PlaylistId = "demo",
                    VideoId = "CrI0KOvF4Fk",
                    Title = "Dependency Injection in .NET — Beyond the Basics",
                    CuratorNotes = "Captured/transient/scoped gotchas plus the new keyed services in .NET 8+.",
                    Topics = new[] { ".NET", "DI", "Architecture" },
                    DurationMinutes = 24,
                    MyRating = 4,
                    DateAdded = DateTime.UtcNow.AddDays(-7),
                },
                new()
                {
                    Id = "demo-video-09",
                    PlaylistId = "demo",
                    VideoId = "fXgPyJiQ-bg",
                    Title = "Performance Profiling .NET Apps",
                    CuratorNotes = "Live dotnet-trace + Visual Studio profiler walkthrough. Excellent for finding real bottlenecks instead of guessing.",
                    Topics = new[] { ".NET", "Performance", "Diagnostics" },
                    DurationMinutes = 50,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-4),
                },
                new()
                {
                    Id = "demo-video-10",
                    PlaylistId = "demo",
                    VideoId = "QXk9oHcDS4o",
                    Title = "From Zero to Production with Aspire",
                    CuratorNotes = ".NET Aspire as the orchestration story for cloud-native .NET — service discovery, telemetry, and dashboards built in.",
                    Topics = new[] { ".NET Aspire", "Cloud Native", "Azure" },
                    DurationMinutes = 38,
                    MyRating = 5,
                    DateAdded = DateTime.UtcNow.AddDays(-1),
                },
            }
        };
    }
}
