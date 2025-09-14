using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Services.Interfaces
{
    public interface IPlaylistService
    {
        Task<IEnumerable<Playlist>> GetAllPlaylistsAsync();
        Task<IEnumerable<Playlist>> GetPublicPlaylistsAsync();
        Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId);
        Task<Playlist?> GetPlaylistByIdAsync(int id);
        Task<Playlist?> GetPlaylistWithSongsAsync(int id);
        Task<Playlist> CreatePlaylistAsync(Playlist playlist);
        Task<Playlist> UpdatePlaylistAsync(Playlist playlist);
        Task<bool> DeletePlaylistAsync(int id);
        Task<bool> AddSongToPlaylistAsync(int playlistId, int songId);
        Task<bool> RemoveSongFromPlaylistAsync(int playlistId, int songId);
        Task<IEnumerable<Song>> GetPlaylistSongsAsync(int playlistId);
        Task<bool> PlaylistExistsAsync(int id);
    }
}
