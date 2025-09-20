using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Interfaces
{
    public interface ISongRepository : IRepository<Song>
    {
        Task<IEnumerable<Song>> GetSongsByMoodAsync(int moodId);
        Task<Song?> GetSongByYouTubeUrlAsync(string youtubeUrl);
        Task<IEnumerable<Song>> SearchSongsAsync(string searchTerm);
        Task<IEnumerable<Song>> GetRecentSongsAsync(int count = 10);
    }
}
