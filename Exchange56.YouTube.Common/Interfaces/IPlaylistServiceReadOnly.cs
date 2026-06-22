using Exchange56.YouTube.Common.DTOs;

namespace Exchange56.YouTube.Common.Interfaces;

/// <summary>
/// Service interface for read-only playlist operations
/// Used by WASM client applications that only need to view playlists
/// Alias for IPlaylistReaderService for consistency with IVideoServiceReadOnly pattern
/// </summary>
public interface IPlaylistServiceReadOnly : IPlaylistReaderService
{
}

