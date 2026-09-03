using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using Exchange56.YouTube.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Exchange56.YouTube.Core.Services;

/// <summary>
/// Service for managing video playlists
/// </summary>
public class PlaylistService : IPlaylistService
{
    private readonly YouTubeDbContext _context;
    private readonly ILogger<PlaylistService> _logger;
    private readonly IPartitionKeyResolver _partitionKeyResolver;

    public PlaylistService(YouTubeDbContext context, ILogger<PlaylistService> logger, IPartitionKeyResolver partitionKeyResolver)
    {
        _context = context;
        _logger = logger;
        _partitionKeyResolver = partitionKeyResolver;
    }

    public async Task<List<PlaylistDto>> GetAllPlaylistsAsync()
    {
        try
        {
            var playlists = await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return playlists.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting all playlists: {ex.Message}");
            throw;
        }
    }

    public async Task<PlaylistDto?> GetPlaylistAsync(string playlistId)
    {
        try
        {
            var playlist = await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .FirstOrDefaultAsync(p => p.Id == playlistId);

            return playlist == null ? null : MapToDto(playlist);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting playlist {playlistId}: {ex.Message}");
            throw;
        }
    }

    public async Task<PlaylistDto> CreatePlaylistAsync(CreatePlaylistRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Playlist title is required");
            }

            var playlistId = Guid.NewGuid().ToString();
            var pK = _partitionKeyResolver.ResolvePartitionKey();
            // Create the new playlist
            // PartitionKey is automatically set to the static constant
            var newPlaylist = new VideoPlaylist
            {
                Id = playlistId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                PlaylistId = request.PlaylistId ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                LastModified = DateTime.UtcNow,
                PartitionKey = pK,
                Videos = new List<RecommendedVideo>()
            };

            _context.VideoPlaylists.Add(newPlaylist);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Created new playlist: {newPlaylist.Id} - {newPlaylist.Title}");

            return MapToDto(newPlaylist);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating playlist: {ex.Message}");
            throw;
        }
    }

    public async Task<PlaylistDto> UpdatePlaylistAsync(string playlistId, UpdatePlaylistRequest request)
    {
        try
        {
            var playlist = await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .FirstOrDefaultAsync(p => p.Id == playlistId);

            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist not found: {playlistId}");
            }

            // Check if new title is unique (if changing title)
            if (!string.IsNullOrWhiteSpace(request.Title) && request.Title != playlist.Title)
            {
                var titleExists = await _context.VideoPlaylists
                    .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                    .AnyAsync(p => p.Id != playlistId && p.Title == request.Title.Trim());

                if (titleExists)
                {
                    throw new InvalidOperationException($"A playlist with the title '{request.Title}' already exists");
                }

                playlist.Title = request.Title.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                playlist.Description = request.Description.Trim();
            }

            playlist.LastModified = DateTime.UtcNow;

            _context.VideoPlaylists.Update(playlist);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Updated playlist: {playlistId}");

            return MapToDto(playlist);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating playlist {playlistId}: {ex.Message}");
            throw;
        }
    }

    public async Task DeletePlaylistAsync(string playlistId)
    {
        try
        {
            var playlist = await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .FirstOrDefaultAsync(p => p.Id == playlistId);

            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist not found: {playlistId}");
            }

            _context.VideoPlaylists.Remove(playlist);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Deleted playlist: {playlistId}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting playlist {playlistId}: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> PlaylistExistsAsync(string playlistId)
    {
        try
        {
            return await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .AnyAsync(p => p.Id == playlistId);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking if playlist exists: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> PlaylistNameExistsAsync(string title)
    {
        try
        {
            return await _context.VideoPlaylists
                .WithPartitionKey(_partitionKeyResolver.ResolvePartitionKey())
                .AnyAsync(p => p.Title == title.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking if playlist name exists: {ex.Message}");
            throw;
        }
    }

    private PlaylistDto MapToDto(VideoPlaylist playlist)
    {
        return new PlaylistDto
        {
            Id = playlist.Id,
            Title = playlist.Title,
            PlaylistId = playlist.PlaylistId,
            Description = playlist.Description,
            CreatedAt = playlist.CreatedAt,
            LastModified = playlist.LastModified,
            Videos = playlist.Videos
                .Select(v => MapVideoToDto(v, playlist.Id))
                .ToList()
        };
    }

    private VideoDto MapVideoToDto(RecommendedVideo video, string playlistId)
    {
        return new VideoDto
        {
            Id = video.Id,
            VideoId = video.VideoId,
            Title = video.Title,
            CuratorNotes = video.CuratorNotes,
            VideoInfo = video.VideoInfo,
            Topics = video.Topics ?? Array.Empty<string>(),
            DurationMinutes = video.DurationMinutes,
            DateAdded = video.DateAdded,
            MyRating = video.MyRating,
            PlaylistId = playlistId
        };
    }
}
