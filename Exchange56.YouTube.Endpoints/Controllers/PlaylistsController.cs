using Exchange56.YouTube.Common.DTOs;
using Exchange56.YouTube.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Exchange56.YouTube.Endpoints.Controllers;

/// <summary>
/// API controller for read-only playlist operations
/// Serves data to WASM and other client applications
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistServiceReadOnly _playlistService;
    private readonly ILogger<PlaylistsController> _logger;

    public PlaylistsController(IPlaylistServiceReadOnly playlistService, ILogger<PlaylistsController> logger)
    {
        _playlistService = playlistService;
        _logger = logger;
    }

    /// <summary>
    /// Get all playlists
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<PlaylistDto>>> GetAllPlaylists()
    {
        try
        {
            var playlists = await _playlistService.GetAllPlaylistsAsync();
            return Ok(playlists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching playlists");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific playlist by ID
    /// </summary>
    [HttpGet("{playlistId}")]
    public async Task<ActionResult<PlaylistDto>> GetPlaylist(string playlistId)
    {
        try
        {
            var playlist = await _playlistService.GetPlaylistAsync(playlistId);
            if (playlist == null)
                return NotFound();

            return Ok(playlist);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching playlist {PlaylistId}", playlistId);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Check if a playlist exists by ID
    /// </summary>
    [HttpGet("{playlistId}/exists")]
    public async Task<ActionResult<bool>> PlaylistExists(string playlistId)
    {
        try
        {
            var exists = await _playlistService.PlaylistExistsAsync(playlistId);
            return Ok(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if playlist exists");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Check if a playlist name already exists
    /// </summary>
    [HttpGet("exists/name")]
    public async Task<ActionResult<bool>> PlaylistNameExists([FromQuery] string title)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest(new { error = "Title cannot be empty" });

            var exists = await _playlistService.PlaylistNameExistsAsync(title);
            return Ok(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if playlist name exists");
            return BadRequest(new { error = ex.Message });
        }
    }
}
