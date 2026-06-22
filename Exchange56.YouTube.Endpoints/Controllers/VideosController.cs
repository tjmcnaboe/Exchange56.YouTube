using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Exchange56.YouTube.Endpoints.Controllers;

/// <summary>
/// API controller for read-only video operations
/// Serves data to WASM and other client applications
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class VideosController : ControllerBase
{
    private readonly IVideoServiceReadOnly _videoService;
    private readonly ILogger<VideosController> _logger;

    public VideosController(IVideoServiceReadOnly videoService, ILogger<VideosController> logger)
    {
        _videoService = videoService;
        _logger = logger;
    }

    /// <summary>
    /// Get all videos in a playlist
    /// </summary>
    [HttpGet("playlist/{playlistId}")]
    public async Task<ActionResult<List<VideoDto>>> GetVideosByPlaylist(string playlistId)
    {
        try
        {
            var videos = await _videoService.GetVideosByPlaylistAsync(playlistId);
            return Ok(videos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching videos for playlist {PlaylistId}", playlistId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific video by ID
    /// </summary>
    [HttpGet("{videoId}")]
    public async Task<ActionResult<VideoDto>> GetVideoById(string videoId, [FromQuery] string playlistId)
    {
        try
        {
            var video = await _videoService.GetVideoByIdAsync(videoId, playlistId);
            if (video == null)
                return NotFound();

            return Ok(video);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching video {VideoId}", videoId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Search videos by title or notes
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<VideoDto>>> SearchVideos([FromQuery] string playlistId, [FromQuery] string term)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest(new { error = "Search term cannot be empty" });

            var videos = await _videoService.SearchVideosAsync(playlistId, term);
            return Ok(videos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching videos");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Filter videos by topic
    /// </summary>
    [HttpGet("filter/topic")]
    public async Task<ActionResult<List<VideoDto>>> FilterByTopic([FromQuery] string playlistId, [FromQuery] string topic)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(topic))
                return BadRequest(new { error = "Topic cannot be empty" });

            var videos = await _videoService.FilterByTopicAsync(playlistId, topic);
            return Ok(videos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering videos by topic");
            return BadRequest(new { error = ex.Message });
        }
    }
}
