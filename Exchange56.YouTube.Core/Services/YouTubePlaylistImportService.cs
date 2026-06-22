using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Exchange56.YouTube.Core.Services;

/// <summary>
/// Service for importing playlists from YouTube using the YouTube Data API v3
/// </summary>
public class YouTubePlaylistImportService : IPlaylistImportService
{
    private readonly string _apiKey;
    private readonly string _applicationName;
    private readonly IVideoService _videoService;
    private readonly ILogger<YouTubePlaylistImportService> _logger;
    private YouTubeService? _youtubeService;

    public YouTubePlaylistImportService(
        IConfiguration configuration,
        IVideoService videoService,
        ILogger<YouTubePlaylistImportService> logger)
    {
        _apiKey = configuration["YouTubeApi:ApiKey"] 
            ?? throw new InvalidOperationException("YouTubeApi:ApiKey configuration is missing");
        _applicationName = configuration["YouTubeApi:ApplicationName"] ?? "Exchange56-YouTube";
        _videoService = videoService;
        _logger = logger;
    }

    /// <summary>
    /// Get or create the YouTube service
    /// </summary>
    private YouTubeService GetYouTubeService()
    {
        if (_youtubeService == null)
        {
            _youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _apiKey,
                ApplicationName = _applicationName
            });
        }
        return _youtubeService;
    }

    /// <summary>
    /// Extract playlist ID from YouTube URL or return the ID if it's already in ID format
    /// </summary>
    private string ExtractPlaylistId(string youtubePlaylistUrl)
    {
        // If it's already just an ID (starts with PL or OLAK), return as-is
        if ((youtubePlaylistUrl.StartsWith("PL") || youtubePlaylistUrl.StartsWith("OLAK")) && youtubePlaylistUrl.Length > 5)
        {
            return youtubePlaylistUrl;
        }

        // Try to extract from URL
        if (youtubePlaylistUrl.Contains("list="))
        {
            var uri = new Uri(youtubePlaylistUrl);
            var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);
            var listId = queryParams["list"];
            if (!string.IsNullOrEmpty(listId))
            {
                return listId;
            }
        }

        throw new ArgumentException($"Invalid YouTube playlist URL or ID: {youtubePlaylistUrl}");
    }

    public async Task<bool> ValidatePlaylistAsync(string youtubePlaylistUrl)
    {
        try
        {
            var playlistId = ExtractPlaylistId(youtubePlaylistUrl);
            var service = GetYouTubeService();

            var request = service.Playlists.List("snippet");
            request.Id = playlistId;
            var response = await request.ExecuteAsync();

            return response.Items != null && response.Items.Count > 0;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Failed to validate playlist: {ex.Message}");
            return false;
        }
    }

    public async Task<PlaylistMetadata> GetPlaylistMetadataAsync(string youtubePlaylistUrl)
    {
        try
        {
            var playlistId = ExtractPlaylistId(youtubePlaylistUrl);
            var service = GetYouTubeService();

            var request = service.Playlists.List("snippet,contentDetails");
            request.Id = playlistId;
            var response = await request.ExecuteAsync();

            if (response.Items == null || response.Items.Count == 0)
            {
                throw new InvalidOperationException($"Playlist not found: {playlistId}");
            }

            var playlist = response.Items[0];
            var metadata = new PlaylistMetadata
            {
                PlaylistId = playlist.Id,
                Title = playlist.Snippet.Title,
                Description = playlist.Snippet.Description ?? string.Empty,
                ItemCount = (int)(playlist.ContentDetails?.ItemCount ?? 0),
                PublishedAt = playlist.Snippet.PublishedAt ?? DateTime.UtcNow,
                ChannelTitle = playlist.Snippet.ChannelTitle,
                ThumbnailUrl = playlist.Snippet.Thumbnails?.High?.Url
            };

            return metadata;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting playlist metadata: {ex.Message}");
            throw;
        }
    }

    public async Task<List<YouTubeVideoInfo>> GetPlaylistVideosAsync(string youtubePlaylistUrl)
    {
        try
        {
            var playlistId = ExtractPlaylistId(youtubePlaylistUrl);
            var service = GetYouTubeService();
            var videos = new List<YouTubeVideoInfo>();
            var nextPageToken = string.Empty;

            // YouTube API returns max 50 items per page, so we need to paginate
            while (true)
            {
                var playlistItemsRequest = service.PlaylistItems.List("snippet,contentDetails");
                playlistItemsRequest.PlaylistId = playlistId;
                playlistItemsRequest.MaxResults = 50;
                playlistItemsRequest.PageToken = nextPageToken;

                var playlistItemsResponse = await playlistItemsRequest.ExecuteAsync();

                if (playlistItemsResponse.Items == null || playlistItemsResponse.Items.Count == 0)
                {
                    break;
                }

                // Collect all video IDs from this page
                var videoIds = playlistItemsResponse.Items
                    .Where(item => item.ContentDetails?.VideoId != null)
                    .Select(item => item.ContentDetails.VideoId)
                    .ToList();

                if (videoIds.Count > 0)
                {
                    // Get detailed video information (duration, statistics)
                    var videosRequest = service.Videos.List("snippet,contentDetails,statistics");
                    videosRequest.Id = string.Join(",", videoIds);
                    var videosResponse = await videosRequest.ExecuteAsync();

                    if (videosResponse.Items != null)
                    {
                        foreach (var video in videosResponse.Items)
                        {
                            var videoInfo = new YouTubeVideoInfo
                            {
                                VideoId = video.Id,
                                Title = video.Snippet.Title,
                                Description = video.Snippet.Description ?? string.Empty,
                                DurationSeconds = ParseISO8601Duration(video.ContentDetails.Duration),
                                PublishedAt = video.Snippet.PublishedAt ?? DateTime.UtcNow,
                                ChannelTitle = video.Snippet.ChannelTitle,
                                ThumbnailUrl = video.Snippet.Thumbnails?.High?.Url,
                                ViewCount = (int)(video.Statistics?.ViewCount ?? 0),
                                LikeCount = (int)(video.Statistics?.LikeCount ?? 0),
                                CommentCount = (int)(video.Statistics?.CommentCount ?? 0)
                            };
                            videos.Add(videoInfo);
                        }
                    }
                }

                nextPageToken = playlistItemsResponse.NextPageToken;
                if (string.IsNullOrEmpty(nextPageToken))
                {
                    break;
                }
            }

            return videos;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting playlist videos: {ex.Message}");
            throw;
        }
    }

    public async Task<List<VideoDto>> ImportPlaylistAsync(string youtubePlaylistUrl, string targetPlaylistId)
    {
        try
        {
            _logger.LogInformation($"Starting import of YouTube playlist: {youtubePlaylistUrl}");

            var videos = await GetPlaylistVideosAsync(youtubePlaylistUrl);
            var importedVideos = new List<VideoDto>();

            // Get existing videos in the target playlist to check for duplicates
            var existingVideos = await _videoService.GetVideosByPlaylistAsync(targetPlaylistId);
            var existingVideoIds = existingVideos.Select(v => v.VideoId).ToHashSet();

            foreach (var youtubeVideo in videos)
            {
                try
                {
                    // Check if video already exists in the target playlist
                    if (existingVideoIds.Contains(youtubeVideo.VideoId))
                    {
                        _logger.LogInformation($"Skipping video (already exists): {youtubeVideo.Title} ({youtubeVideo.VideoId})");
                        continue;
                    }

                    // Convert YouTube video to VideoDto
                    var videoDto = new VideoDto
                    {
                        VideoId = youtubeVideo.VideoId,
                        Title = youtubeVideo.Title,
                        VideoInfo = youtubeVideo.Description,
                        DurationMinutes = youtubeVideo.DurationSeconds.HasValue
                            ? (int)Math.Ceiling(youtubeVideo.DurationSeconds.Value / 60.0)
                            : 0,
                        PlaylistId = targetPlaylistId,
                        DateAdded = DateTime.UtcNow,
                        Topics = ExtractTopicsFromDescription(youtubeVideo.Description),
                        MyRating = 0
                    };

                    // Save to the database
                    var created = await _videoService.CreateVideoAsync(videoDto);
                    importedVideos.Add(created);
                    _logger.LogInformation($"Imported video: {videoDto.Title}");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Failed to import video {youtubeVideo.VideoId}: {ex.Message}");
                    // Continue with next video
                }
            }

            _logger.LogInformation($"Successfully imported {importedVideos.Count} videos");
            return importedVideos;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error importing playlist: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Parse ISO 8601 duration format (e.g., PT1H30M45S) to seconds
    /// </summary>
    private int ParseISO8601Duration(string duration)
    {
        if (string.IsNullOrEmpty(duration))
            return 0;

        try
        {
            var timespan = System.Xml.XmlConvert.ToTimeSpan(duration);
            return (int)timespan.TotalSeconds;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Extract potential topics from video description
    /// This is a simple implementation that looks for common keywords
    /// </summary>
    private string[] ExtractTopicsFromDescription(string description)
    {
        if (string.IsNullOrEmpty(description))
            return Array.Empty<string>();

        var commonTopics = new[] { "tutorial", "guide", "how-to", "tips", "tricks", "beginner", "advanced", 
                                   "intermediate", "nodejs", "csharp", "javascript", "python", "react", "angular",
                                   "vue", "typescript", "sql", "database", "api", "rest", "graphql", "web", 
                                   "mobile", "desktop", "game", "ai", "machine learning", "deep learning" };

        var descriptionLower = description.ToLower();
        var foundTopics = new List<string>();

        foreach (var topic in commonTopics)
        {
            if (descriptionLower.Contains(topic) && !foundTopics.Contains(topic))
            {
                foundTopics.Add(topic);
            }
        }

        return foundTopics.Take(3).ToArray(); // Return top 3 topics
    }
}
