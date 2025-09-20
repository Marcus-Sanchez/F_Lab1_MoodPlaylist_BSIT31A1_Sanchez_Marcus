using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Services.Interfaces
{
    public interface ISongService
    {
        Task<IEnumerable<Song>> GetAllSongsAsync();
        Task<IEnumerable<Song>> GetSongsByMoodAsync(int moodId);
        Task<Song?> GetSongByIdAsync(int id);
        Task<Song?> GetSongByYouTubeUrlAsync(string youtubeUrl);
        Task<IEnumerable<Song>> SearchSongsAsync(string searchTerm);
        Task<IEnumerable<Song>> GetRecentSongsAsync(int count = 10);
        Task<Song> CreateSongAsync(Song song);
        Task<Song> UpdateSongAsync(Song song);
        Task<bool> DeleteSongAsync(int id);
        Task<bool> SongExistsAsync(int id);
        Task<string> ExtractYouTubeVideoIdAsync(string youtubeUrl);
        Task<bool> IsValidYouTubeUrlAsync(string youtubeUrl);
    }
}
