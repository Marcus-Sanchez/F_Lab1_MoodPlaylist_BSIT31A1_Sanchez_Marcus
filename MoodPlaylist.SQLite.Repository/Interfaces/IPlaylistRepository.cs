using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Interfaces
{
    public interface IPlaylistRepository : IRepository<Playlist>
    {
        Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId);
        Task<IEnumerable<Playlist>> GetPublicPlaylistsAsync();
        Task<Playlist?> GetPlaylistWithSongsAsync(int id);
        Task AddSongToPlaylistAsync(int playlistId, int songId, int order);
        Task RemoveSongFromPlaylistAsync(int playlistId, int songId);
        Task UpdateSongOrderInPlaylistAsync(int playlistId, int songId, int newOrder);
        Task<IEnumerable<Song>> GetPlaylistSongsAsync(int playlistId);
    }
}
