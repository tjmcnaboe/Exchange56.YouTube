using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using Exchange56.YouTube.Core.Models;
using Exchange56.YouTube.Core.Repositories;

namespace Exchange56.YouTube.Core.Services;

/// <summary>
/// Server-side implementation of IVideoService using EF Core
/// Used for Server-Side Blazor applications with direct database access
/// </summary>
public class EFCoreVideoService : IVideoService
{
    private readonly IVideoRepository _repository;

    public EFCoreVideoService(IVideoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VideoDto>> GetVideosByPlaylistAsync(string playlistId)
    {
        var videos = await _repository.GetAllAsync(playlistId);
        return MapToDto(videos);
    }

    public async Task<VideoDto?> GetVideoByIdAsync(string videoId, string playlistId)
    {
        var video = await _repository.GetByIdAsync(videoId, playlistId);
        return video == null ? null : MapToDto(video);
    }

    public async Task<VideoDto> CreateVideoAsync(VideoDto videoDto)
    {
        var video = MapFromDto(videoDto);
        var created = await _repository.AddAsync(video);
        return MapToDto(created);
    }

    public async Task<VideoDto> UpdateVideoAsync(VideoDto videoDto)
    {
        var video = MapFromDto(videoDto);
        var updated = await _repository.UpdateAsync(video);
        return MapToDto(updated);
    }

    public async Task DeleteVideoAsync(string videoId, string playlistId)
    {
        await _repository.DeleteAsync(videoId, playlistId);
    }

    public async Task<List<VideoDto>> SearchVideosAsync(string playlistId, string searchTerm)
    {
        var videos = await _repository.SearchAsync(playlistId, searchTerm);
        return MapToDto(videos);
    }

    public async Task<List<VideoDto>> FilterByTopicAsync(string playlistId, string topic)
    {
        var videos = await _repository.FilterByTopicAsync(playlistId, topic);
        return MapToDto(videos);
    }

    public async Task<List<string>> GetAvailableTopicsAsync(string playlistId)
    {
        var videos = await _repository.GetAllAsync(playlistId);
        return videos
            .SelectMany(v => v.Topics ?? Array.Empty<string>())
            .Distinct()
            .OrderBy(t => t)
            .ToList();
    }

    public async Task<List<VideoDto>> GetVideosSortedByRatingAsync(string playlistId, bool descending = true)
    {
        var videos = await _repository.GetAllAsync(playlistId);
        var sorted = descending
            ? videos.OrderByDescending(v => v.MyRating).ToList()
            : videos.OrderBy(v => v.MyRating).ToList();
        return MapToDto(sorted);
    }

    public async Task<List<VideoDto>> GetRecentVideosAsync(string playlistId, int count = 10)
    {
        var videos = await _repository.GetAllAsync(playlistId);
        return MapToDto(videos.Take(count).ToList());
    }

    /// <summary>
    /// Map RecommendedVideo to VideoDto
    /// </summary>
    private static VideoDto MapToDto(RecommendedVideo video)
    {
        return new VideoDto
        {
            Id = video.Id,
            VideoId = video.VideoId,
            Title = video.Title,
            CuratorNotes = video.CuratorNotes,
            VideoInfo = video.VideoInfo,
            Topics = video.Topics,
            DurationMinutes = video.DurationMinutes,
            DateAdded = video.DateAdded,
            MyRating = video.MyRating,
            PlaylistId = video.PlaylistId
        };
    }

    /// <summary>
    /// Map VideoDto to RecommendedVideo
    /// </summary>
    private static RecommendedVideo MapFromDto(VideoDto dto)
    {
        return new RecommendedVideo
        {
            Id = string.IsNullOrEmpty(dto.Id) ? Guid.NewGuid().ToString() : dto.Id,
            VideoId = dto.VideoId,
            Title = dto.Title,
            CuratorNotes = dto.CuratorNotes,
            VideoInfo = dto.VideoInfo,
            Topics = dto.Topics,
            DurationMinutes = dto.DurationMinutes,
            DateAdded = dto.DateAdded == default ? DateTime.UtcNow : dto.DateAdded,
            MyRating = dto.MyRating,
            PlaylistId = dto.PlaylistId
        };
    }

    /// <summary>
    /// Map list of RecommendedVideos to DTOs
    /// </summary>
    private static List<VideoDto> MapToDto(List<RecommendedVideo> videos)
    {
        return videos.Select(MapToDto).ToList();
    }
}
