# Exchange56.YouTube - Recommendation Component

A production-ready Blazor component library for showcasing curated YouTube playlist recommendations with personal metadata and filtering capabilities.

## Quick Start

### Prerequisites
- .NET 10 SDK
- Visual Studio 2022 or later (or VS Code with C# extensions)
- Azure Cosmos DB (cloud) or [Azure Cosmos DB Emulator](https://learn.microsoft.com/en-us/azure/cosmos-db/local-emulator) (local development)
- YouTube API key (for playlist imports)

### Server-Side Blazor Setup (DemoBlazor)

1. **Configure Cosmos DB connection** in `DemoBlazor/appsettings.json`:

   For local development with Cosmos DB Emulator:
   ```json
   {
     "ConnectionStrings": {
       "CosmosDb": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw=="
     },
     "CosmosDb": {
       "DatabaseName": "RedStripes"
     }
   }
   ```

   For production (Azure Cosmos DB):
   ```json
   {
     "ConnectionStrings": {
       "CosmosDb": "AccountEndpoint=https://your-account.documents.azure.com:443/;AccountKey=your-key=="
     },
     "CosmosDb": {
       "DatabaseName": "YouTubeRecommendations"
     }
   }
   ```

2. **Configure YouTube API** (optional, for playlist imports) in `DemoBlazor/appsettings.json`:
   ```json
   {
     "YouTubeApi": {
       "ApiKey": "YOUR_YOUTUBE_API_KEY",
       "ApplicationName": "YourAppName"
     }
   }
   ```

3. **Run the application**:
   ```bash
   dotnet run --project DemoBlazor/DemoBlazor.csproj
   ```

   Navigate to `https://localhost:7212` and visit `/video-recommendations` page.

### WebAssembly Blazor Setup (DemoBlazorWasm + DemoApi)

The WASM client communicates with the backend via HTTP API.

1. **Configure Cosmos DB** in `DemoApi/appsettings.json` (same as above)

2. **Start the API server** in one terminal:
   ```bash
   dotnet run --project DemoApi/DemoApi.csproj
   ```
   API runs at `https://localhost:7163`

3. **Start the WASM app** in another terminal:
   ```bash
   dotnet run --project DemoBlazorWasm/DemoBlazorWasm.csproj
   ```
   Navigate to `https://localhost:7264`

The WASM client automatically connects to the API via `HttpClient`.

## Architecture

### Project Structure

```
Exchange56.YouTube/
├── Exchange56.YouTube.Common/           # Shared models, DTOs, interfaces
│   ├── Models/
│   │   ├── RecommendedVideo.cs         # Domain model
│   │   └── VideoPlaylist.cs            # Playlist model
│   ├── DTOs/
│   │   ├── VideoDto.cs                 # API contract
│   │   └── PlaylistDto.cs              # API contract
│   └── Interfaces/
│       └── IVideoService.cs            # Service contract
│
├── Exchange56.YouTube.Core/             # Server-side data access (EF Core + Cosmos DB)
│   ├── YouTubeDbContext.cs             # EF Core DbContext
│   ├── CosmosDbSettings.cs             # Configuration
│   ├── ServiceCollectionExtensions.cs  # DI extensions
│   ├── Repositories/
│   │   └── VideoRepository.cs          # Data access layer
│   └── Services/
│       └── EFCoreVideoService.cs       # IVideoService implementation
│
├── Exchange56.YouTube.Components.Radzen/ # Blazor component library
│   ├── YouTubeRecommendationViewer.razor  # Main viewer component
│   ├── VideoMetadataSidebar.razor         # Metadata display
│   ├── VideoFilterPanel.razor             # Filtering UI
│   ├── VideoPlaylistListComponent.razor   # Playlist viewer with numbering
│   └── YouTubeRecommendationViewer.razor.css
│
├── Exchange56.YouTube.Endpoints/        # API endpoint handlers (future)
│
├── DemoBlazor/                          # Server-Side Blazor demo app
│   ├── Components/Pages/
│   │   └── VideoRecommendations.razor  # Demo page
│   ├── Program.cs                      # DI configuration
│   └── appsettings.json                # Cosmos DB config
│
└── DemoApi/                             # ASP.NET Core API host (future)
```

## Two-Phase Architecture

### Phase 1: Server-Side Blazor (✅ Implemented)
- DemoBlazor uses `EFCoreVideoService` directly
- Direct EF Core access to Cosmos DB
- No HTTP overhead

### Phase 2: WebAssembly (Future)
- DemoApi hosts endpoints from Exchange56.YouTube.Endpoints
- WASM client uses `HttpClientVideoService` (to be created)
- Same `IVideoService` interface enables reuse

## Configuration Options

### Cosmos DB Configuration

The application supports multiple ways to configure Cosmos DB connection:

#### Option 1: Connection String (Recommended)

Add to `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "CosmosDb": "AccountEndpoint=https://your-account.documents.azure.com:443/;AccountKey=your-key=="
  },
  "CosmosDb": {
    "DatabaseName": "YouTubeRecommendations"
  }
}
```

**Environment Variables** (override `appsettings.json`):
```bash
# Windows PowerShell
$env:ConnectionStrings__CosmosDb = "AccountEndpoint=https://...;AccountKey=..."
$env:CosmosDb__DatabaseName = "YouTubeRecommendations"

# Linux/macOS
export ConnectionStrings__CosmosDb="AccountEndpoint=https://...;AccountKey=..."
export CosmosDb__DatabaseName="YouTubeRecommendations"
```

#### Option 2: Account Endpoint + Key (Alternative)

```json
{
  "CosmosDb": {
    "AccountEndpoint": "https://your-account.documents.azure.com:443/",
    "AccountKey": "your-account-key",
    "DatabaseName": "YouTubeRecommendations"
  }
}
```

### Local Development with Cosmos DB Emulator

**Start the emulator** (if not already running):
```bash
# Windows: Start from Start Menu or use Windows Terminal
# macOS/Linux: Use Docker
docker run -p 8081:8081 --name cosmos-emulator mcr.microsoft.com/cosmosdb/linux/emulator:latest
```

**Default emulator settings** (`appsettings.Development.json`):
```json
{
  "ConnectionStrings": {
    "CosmosDb": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw=="
  },
  "CosmosDb": {
    "DatabaseName": "RedStripes"
  }
}
```

### YouTube API Configuration

Required only if using playlist import features (`IPlaylistImportService`).

```json
{
  "YouTubeApi": {
    "ApiKey": "YOUR_API_KEY",
    "ApplicationName": "MyApplication"
  }
}
```

**Get a YouTube API Key**:
1. Go to [Google Cloud Console](https://console.cloud.google.com)
2. Create a new project
3. Enable YouTube Data API v3
4. Create an API key in Credentials
5. Add to `appsettings.json`

### Cosmos DB Container Configuration

| Configuration | Default | Purpose |
|---------------|---------|---------|
| `VideoPlaylistsContainerName` | `"VideoPlaylists"` | Cosmos container for storing video playlists |
| `DatabaseName` | `"RedStripes"` | Cosmos database name |

These can be customized in code when calling `AddYouTubeServices()`:

```csharp
builder.Services.AddYouTubeServices(
    services,
    connectionString,
    databaseName: "CustomDatabase",
    videoPlaylistsContainerName: "CustomContainer"
);
```

### Logging Configuration

Configure logging levels in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Exchange56.YouTube": "Debug"
    }
  }
}
```

**Log Levels**: `Trace` < `Debug` < `Information` < `Warning` < `Error` < `Critical`

### CORS Configuration (API Only)

For WASM clients connecting from different origins, the API includes CORS configuration:

```csharp
// In DemoApi/Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWasm", policy =>
    {
        policy.WithOrigins("https://localhost:7264")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

To add additional origins:
```csharp
policy.WithOrigins("https://localhost:7264", "https://example.com")
```

Or allow all origins (development only):
```csharp
policy.AllowAnyOrigin()
      .AllowAnyMethod()
      .AllowAnyHeader();
```

### Configuration Priority

Settings are resolved in this order (highest to lowest priority):
1. Environment variables
2. `appsettings.{Environment}.json` (e.g., `appsettings.Development.json`)
3. `appsettings.json`
4. Default values in code

## Cosmos DB Setup

## Cosmos DB Setup

### Database and Container Creation

When the application starts, the database and container are created automatically if they don't exist.

**Data Structure**:
- **Database**: `RedStripes` (configurable)
- **Container**: `VideoPlaylists` (configurable, partition key: `/PlaylistId`)

### Data Seeding

The application includes a data seeder that populates the database with curated demo playlists.

**Server-Side Blazor** (DemoBlazor) - Seeds on startup:
```csharp
// Program.cs
await app.Services.SeedYouTubeDataAsync();
```

The seeder is **idempotent** — it safely detects existing data and doesn't duplicate entries.

### Partition Key Strategy

Videos are partitioned by `PlaylistId` for efficient querying and filtering. This is automatically managed through:
- `DefaultPartitionKeyResolver` - Default implementation
- `IPartitionKeyResolver` - Interface for custom implementations

Register a custom resolver:
```csharp
builder.Services.AddScoped<IPartitionKeyResolver, MyCustomResolver>();
// Don't call AddYouTubePartitionKeyResolver() to avoid conflicts
```

## Usage

### Server-Side Blazor (DemoBlazor)

Direct access to Cosmos DB via EF Core. No HTTP overhead.

**1. Configure services** in `Program.cs`:

```csharp
using Exchange56.YouTube.Core;
using Radzen;

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add Radzen services
builder.Services.AddRadzenComponents();

// Add YouTube services with direct Cosmos DB access
builder.Services.AddYouTubeServices(builder.Configuration);

// Register partition key resolver (required for queries)
builder.Services.AddYouTubePartitionKeyResolver();

// Seed demo data
var app = builder.Build();
await app.Services.SeedYouTubeDataAsync();
```

**2. Use the component** in a Razor page:

```razor
@page "/video-recommendations"
@using Exchange56.YouTube.RadzenComponents
@rendermode InteractiveServer

<PageTitle>Video Recommendations</PageTitle>

<YouTubeRecommendationViewer PlaylistId="demo-playlist" />

@code {
    // Component handles state management automatically
}
```

**3. Inject services** for custom queries:

```razor
@page "/custom-videos"
@inject IVideoService VideoService
@rendermode InteractiveServer

@code {
    private List<VideoDto> videos = [];

    protected override async Task OnInitializedAsync()
    {
        videos = await VideoService.GetVideosByPlaylistAsync("my-playlist");
    }
}
```

### WebAssembly Blazor (DemoBlazorWasm)

HTTP-based client connecting to remote API. Suitable for cross-domain scenarios.

**1. Start the API server** (`DemoApi`):

```csharp
// DemoApi/Program.cs
builder.Services.AddYouTubeServices(builder.Configuration);
builder.Services.AddYouTubePartitionKeyResolver();

// API controllers automatically registered from Exchange56.YouTube.Endpoints
builder.Services.AddControllers()
    .AddApplicationPart(typeof(PlaylistsController).Assembly);
```

**2. Configure WASM client** in `Program.cs`:

```csharp
// DemoBlazorWasm/Program.cs
var apiBaseUrl = "https://localhost:7163";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Use read-only interfaces for WASM (no mutations)
builder.Services.AddScoped<IVideoServiceReadOnly, HttpClientVideoService>();
builder.Services.AddScoped<IPlaylistServiceReadOnly, HttpClientPlaylistService>();
```

**3. Use read-only services** in components:

```razor
@page "/videos"
@inject IVideoServiceReadOnly VideoService
@rendermode InteractiveWebAssembly

@code {
    private List<VideoDto> videos = [];

    protected override async Task OnInitializedAsync()
    {
        // Read-only operations only (no mutations)
        videos = await VideoService.GetVideosByPlaylistAsync("my-playlist");
    }
}
```

## IVideoService Interface

The `IVideoService` interface provides these operations:

| Method | Description |
|--------|-------------|
| `GetVideosByPlaylistAsync(playlistId)` | Get all videos in a playlist |
| `GetVideoByIdAsync(videoId, playlistId)` | Get single video |
| `CreateVideoAsync(videoDto)` | Create new recommendation |
| `UpdateVideoAsync(videoDto)` | Update existing recommendation |
| `DeleteVideoAsync(videoId, playlistId)` | Delete recommendation |
| `SearchVideosAsync(playlistId, term)` | Search by title/notes |
| `FilterByDifficultyAsync(playlistId, difficulty)` | Filter by difficulty |
| `FilterByTopicAsync(playlistId, topic)` | Filter by topic tag |
| `GetAvailableTopicsAsync(playlistId)` | Get all unique topics |
| `MarkAsWatchedAsync(videoId, playlistId)` | Mark as watched |
| `MarkAsUnwatchedAsync(videoId, playlistId)` | Mark as unwatched |
| `GetVideosSortedByRatingAsync(playlistId, descending)` | Sort by rating |
| `GetRecentVideosAsync(playlistId, count)` | Get recent additions |

## Component API

### YouTubeRecommendationViewer

The main component that combines player, metadata, and filters.

**Parameters:**
- `PlaylistId` (string, required): Cosmos DB playlist partition key

**Features:**
- Embedded YouTube player (16:9 responsive)
- Live rating updates with auto-save
- Watched state toggle with timestamp
- Notes editor with auto-save
- **Featured checkbox** - Toggle featured status
- **Sort Order editor** - Set curated display order (null = exclude from curated lists)
- Topic and difficulty filtering
- Search by title or notes
- Video grid with selection

**Curation UI:**
When editing a video, you can:
1. Toggle **Featured** to highlight important videos
2. Set **Sort Order** (e.g., 1, 2, 3) to order them within curated lists
3. Leave **Sort Order** empty (`null`) for videos that shouldn't be in curated ordering

### VideoMetadataSidebar

Reusable metadata display component.

**Parameters:**
- `Video` (VideoDto?, required): Video to display
- `ReadOnly` (bool): Disable editing

### VideoFilterPanel

Filter UI component with two-way binding.

**Parameters:**
- `SelectedTopic` (string?): Selected topic filter
- `SelectedDifficulty` (string?): Selected difficulty
- `SearchTerm` (string?): Search text
- `ShowWatchedOnly` (bool): Toggle watched filter
- `AvailableTopics` (List<string>): Available topics
- `DifficultyLevels` (List<string>): Available difficulties

### VideoPlaylistListComponent

A specialized playlist viewer component optimized for displaying curated video lists with optional numbering (perfect for Top 10 lists, rankings, etc.).

**Parameters:**
- `PlaylistId` (string, required): The playlist ID to load
- `SelectedVideoId` (string?, optional): Currently selected video ID
- `OnVideoSelected` (EventCallback<VideoDto>, required): Callback when a video is clicked
- `ShowFilters` (bool, optional, default: false): Show/hide the filter panel
- `NumberingMode` (string, optional, default: "None"): How to number the videos
  - `"None"` - No numbering displayed
  - `"Ascending"` - Number from 1 to N (e.g., `(1)`, `(2)`, `(3)`)
  - `"Descending"` - Number from N to 1 (e.g., `(10)`, `(9)`, `(8)`)

**Features:**
- Video thumbnail and title display
- Description/curator notes preview
- Duration display at bottom
- Curator Notes button - Click to view full notes in a modal dialog
- Topic filtering (when `ShowFilters="true"`)
- Search by title, description, or curator notes (when `ShowFilters="true"`)
- Optional automatic numbering for ordered lists
- Responsive design (mobile and desktop)

**Usage Examples:**

Standard playlist view:
```razor
<VideoPlaylistListComponent PlaylistId="my-playlist-id"
                            ShowFilters="true"
                            OnVideoSelected="@HandleVideoSelection" />
```

Top 10 list with ascending numbering:
```razor
<VideoPlaylistListComponent PlaylistId="top-10-videos"
                            ShowFilters="false"
                            NumberingMode="Ascending"
                            OnVideoSelected="@HandleVideoSelection" />
```

Countdown list with descending numbering:
```razor
<VideoPlaylistListComponent PlaylistId="countdown-list"
                            ShowFilters="false"
                            NumberingMode="Descending"
                            OnVideoSelected="@HandleVideoSelection" />
```

**Numbering Behavior:**
- Numbers are displayed in the video title as `(1) Video Title`, `(2) Video Title`, etc.
- Numbering updates dynamically based on filtered/searched results
- For **Descending** mode: If you have 10 videos and filter to 5, they'll be numbered (5), (4), (3), (2), (1)
- For **Ascending** mode: The same 5 filtered videos will be numbered (1), (2), (3), (4), (5)

## Data Models

### RecommendedVideo

```csharp
public class RecommendedVideo
{
	public string Id { get; set; }              // Cosmos DB ID
	public string VideoId { get; set; }         // YouTube ID
	public string Title { get; set; }
	public string MyNotes { get; set; }         // Why recommended
	public string Difficulty { get; set; }      // Beginner|Intermediate|Advanced
	public string[] Topics { get; set; }        // Tags
	public int DurationMinutes { get; set; }
	public DateTime DateAdded { get; set; }
	public int MyRating { get; set; }           // 0-5 stars
	public string[] KeyLearnings { get; set; }
	public bool IsWatched { get; set; }
	public DateTime? WatchedAt { get; set; }
	public string PlaylistId { get; set; }      // Partition key
	public int? SortOrder { get; set; }         // Display order (null = not curated)
	public bool Featured { get; set; }          // Highlights video as featured
}
```

#### Video Curation & Display Order

The `SortOrder` and `Featured` properties enable curated "top 10" style lists:

**SortOrder** (`int?` - nullable):
- `null`: Video is not part of curated ordering
- `1, 2, 3, ...`: Videos with values sort before those without (lower numbers first)
- Use case: "Top 10 Videos" - set `SortOrder = 1-10` for featured videos

**Featured** (`bool`):
- `false` (default): Regular video
- `true`: Highlights the video in the list

**Query Pattern** (sort with Featured > SortOrder > DateAdded):
```csharp
var sortedVideos = videos
	.OrderBy(v => v.Featured ? 0 : 1)        // Featured first
	.ThenBy(v => v.SortOrder.HasValue ? 0 : 1) // Then curated
	.ThenBy(v => v.SortOrder)                 // Then by order
	.ThenByDescending(v => v.DateAdded);      // Then by date
```

**Import Workflow**:
- Imported playlists have `SortOrder = null` and `Featured = false` by default
- Manually edit videos in the UI to set `SortOrder` and `Featured` values
- Non-breaking change: Existing videos automatically default to non-curated state

## Building & Running

```bash
dotnet build
dotnet run --project DemoBlazor/DemoBlazor.csproj
```

Navigate to `/video-recommendations` to view the demo page.

## NuGet Packages

| Package | Version | Used In |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore.Cosmos | 10.0.0 | Core |
| Microsoft.Extensions.Configuration | 10.0.0 | Core |
| Radzen.Blazor | 10.4.9 | Components.Radzen, DemoBlazor |
| Microsoft.AspNetCore.Components | 10.0.9 | Components.Radzen |

## Troubleshooting

### Cosmos DB Connection Issues

**Error: "Cosmos DB connection string is missing"**
- Ensure `appsettings.json` contains `ConnectionStrings:CosmosDb`
- Check environment variables (they override `appsettings.json`)
- Run `dotnet user-secrets list` to verify secrets are configured

**Error: "Failed to connect to localhost:8081"**
- Ensure Cosmos DB Emulator is running
- Check firewall settings (port 8081)
- On Windows, restart the emulator: `Stop-Process -Name "CosmosDB.Emulator" -Force`

**Error: "Database/Container not found"**
- The app automatically creates them on first run
- Verify database name matches configuration
- Check Cosmos DB quota and throughput settings

### API Connection Issues (WASM)

**CORS errors when connecting to API**
- Verify WASM client port matches `WithOrigins()` in API setup
- Check that API server is running on the configured port
- Ensure CORS policy is registered: `app.UseCors("AllowWasm")`

**Endpoint not found (404)**
- Verify API controllers are registered: `AddApplicationPart(typeof(PlaylistsController).Assembly)`
- Check that route prefixes match expected endpoints
- Ensure HTTP methods (GET, POST, etc.) are correct

### Data Issues

**No data appears in UI**
- Verify `SeedYouTubeDataAsync()` was called (check logs)
- Confirm database and container were created in Cosmos DB
- Check partition key matches (`PlaylistId`)
- Ensure `IPartitionKeyResolver` is registered

**Duplicate data after restart**
- The seeder is idempotent by design
- If duplicates appear, check for custom seeding logic
- Clear the container and restart (production data will be lost)

### Performance Issues

**Slow query performance**
- Create composite indexes in Cosmos DB for frequently filtered fields
- Use `GetVideosSortedByRatingAsync()` instead of client-side sorting
- Batch operations where possible

**High RU (Request Units) consumption**
- Review query patterns; unnecessary reads increase cost
- Use point reads (`GetVideoByIdAsync`) instead of queries
- Consider raising provisioned throughput during peak times

## Environment-Specific Configuration

### Development
```json
{
  "Logging": { "LogLevel": { "Default": "Debug" } },
  "ConnectionStrings": {
    "CosmosDb": "AccountEndpoint=https://localhost:8081/;AccountKey=..."
  }
}
```

### Staging
```json
{
  "Logging": { "LogLevel": { "Default": "Information" } },
  "ConnectionStrings": {
    "CosmosDb": "AccountEndpoint=https://staging-cosmos.documents.azure.com:443/;AccountKey=..."
  }
}
```

### Production
```json
{
  "Logging": { "LogLevel": { "Default": "Warning" } },
  "ConnectionStrings": {
    "CosmosDb": "AccountEndpoint=https://prod-cosmos.documents.azure.com:443/;AccountKey=..."
  },
  "AllowedHosts": "yourdomain.com"
}
```

Use environment-specific files:
- `appsettings.Development.json` (local dev)
- `appsettings.Staging.json` (staging env)
- `appsettings.Production.json` (production env)

The app automatically loads the correct file based on `ASPNETCORE_ENVIRONMENT`.

## Future Enhancements

- [x] Curated video ordering with SortOrder and Featured flags
- [ ] Phase 2: HttpClientVideoService for WASM
- [ ] Phase 2: API endpoints in Exchange56.YouTube.Endpoints
- [ ] Add video creation/edit dialog
- [ ] Pagination for large playlists
- [ ] Real-time sync with SignalR
- [ ] Video sharing with custom contexts
- [ ] Personal timestamps/bookmarks
- [ ] Export/import playlists as JSON
- [ ] Analytics dashboard

## License

This project is licensed under the MIT License with an AI Training Restriction - see the [LICENSE](LICENSE) file for details.

### AI Training Restriction

This software is licensed for **human use only**. The source code, documentation, and associated files **may not** be used for training, fine-tuning, or developing machine learning models, artificial intelligence systems, or large language models (LLMs) without explicit prior written permission from the copyright holder.

This restriction applies to all automated data collection and AI/ML training purposes. Standard use by developers, including AI-assisted coding tools for personal development work, is permitted.
