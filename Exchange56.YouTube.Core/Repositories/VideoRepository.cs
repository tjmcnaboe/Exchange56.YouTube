using Microsoft.EntityFrameworkCore;
using Exchange56.YouTube.Core.Models;
using Exchange56.YouTube.Common.Interfaces;

namespace Exchange56.YouTube.Core.Repositories;

/// <summary>
/// Repository for RecommendedVideo data access operations.
/// Videos are stored as a nested array inside the parent
/// <see cref="VideoPlaylist"/> document, so each call resolves to a single
/// Cosmos point read followed by in-memory work.
/// </summary>
public interface IVideoRepository
{
    Task<List<RecommendedVideo>> GetAllAsync(string playlistId);
    Task<RecommendedVideo?> GetByIdAsync(string id, string playlistId);
    Task<RecommendedVideo> AddAsync(RecommendedVideo video);
    Task<RecommendedVideo> UpdateAsync(RecommendedVideo video);
    Task DeleteAsync(string id, string playlistId);
    Task<List<RecommendedVideo>> SearchAsync(string playlistId, string searchTerm);
    Task<List<RecommendedVideo>> FilterByTopicAsync(string playlistId, string topic);
    Task SaveChangesAsync();
}

/// <summary>
/// Implementation of IVideoRepository using EF Core against an embedded
/// owned collection inside <see cref="VideoPlaylist"/>.
/// </summary>
public class VideoRepository : IVideoRepository
{
    private readonly YouTubeDbContext _context;
    private readonly IPartitionKeyResolver _partitionKeyResolver;

    public VideoRepository(YouTubeDbContext context, IPartitionKeyResolver partitionKeyResolver)
    {
        _context = context;
        _partitionKeyResolver = partitionKeyResolver;
    }

    public async Task<List<RecommendedVideo>> GetAllAsync(string playlistId)
    {
        var playlist = await LoadPlaylistAsync(playlistId);
        return playlist?.Videos
            .OrderByDescending(v => v.DateAdded)
            .ToList() ?? new List<RecommendedVideo>();
    }

    public async Task<RecommendedVideo?> GetByIdAsync(string id, string playlistId)
    {
        var playlist = await LoadPlaylistAsync(playlistId);
        return playlist?.Videos.FirstOrDefault(v => v.Id == id);
    }

    public async Task<RecommendedVideo> AddAsync(RecommendedVideo video)
    {
        var playlist = await LoadPlaylistAsync(video.PlaylistId)
            ?? await CreatePlaylistAsync(video.PlaylistId);

        if (string.IsNullOrEmpty(video.Id))
        {
            video.Id = Guid.NewGuid().ToString();
        }

        playlist.Videos.Add(video);
        playlist.LastModified = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return video;
    }

    public async Task<RecommendedVideo> UpdateAsync(RecommendedVideo video)
    {
        var playlist = await LoadPlaylistAsync(video.PlaylistId)
            ?? throw new InvalidOperationException($"Playlist {video.PlaylistId} not found");

        var index = playlist.Videos.FindIndex(v => v.Id == video.Id);
        if (index < 0)
        {
            throw new InvalidOperationException($"Video {video.Id} not found in playlist {video.PlaylistId}");
        }

        playlist.Videos[index] = video;
        playlist.LastModified = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return video;
    }

    public async Task DeleteAsync(string id, string playlistId)
    {
        var playlist = await LoadPlaylistAsync(playlistId);
        if (playlist == null)
        {
            return;
        }

        var removed = playlist.Videos.RemoveAll(v => v.Id == id);
        if (removed > 0)
        {
            playlist.LastModified = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<RecommendedVideo>> SearchAsync(string playlistId, string searchTerm)
    {
        var term = searchTerm?.ToLowerInvariant() ?? string.Empty;
        var playlist = await LoadPlaylistAsync(playlistId);
        if (playlist == null)
        {
            return new List<RecommendedVideo>();
        }

        return playlist.Videos
            .Where(v => v.Title.ToLowerInvariant().Contains(term)
                     || v.CuratorNotes.ToLowerInvariant().Contains(term)
                     || v.VideoInfo.ToLowerInvariant().Contains(term))
            .OrderByDescending(v => v.DateAdded)
            .ToList();
    }

    public async Task<List<RecommendedVideo>> FilterByTopicAsync(string playlistId, string topic)
    {
        var playlist = await LoadPlaylistAsync(playlistId);
        if (playlist == null)
        {
            return new List<RecommendedVideo>();
        }

        return playlist.Videos
            .Where(v => v.Topics.Contains(topic))
            .OrderByDescending(v => v.DateAdded)
            .ToList();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Cosmos point read: id + partition key.
    /// </summary>
    private Task<VideoPlaylist?> LoadPlaylistAsync(string playlistId)
    {
        return _context.VideoPlaylists
            .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
            .FirstOrDefaultAsync(p => p.Id == playlistId);
    }

    private async Task<VideoPlaylist> CreatePlaylistAsync(string playlistId)
    {
        var playlist = new VideoPlaylist
        {
            Id = playlistId,
            PlaylistId = playlistId,
            Title = playlistId,
            PartitionKey = _partitionKeyResolver.ResolvePartitionKey(),
        };

        _context.VideoPlaylists.Add(playlist);
        await _context.SaveChangesAsync();
        return playlist;
    }
}
