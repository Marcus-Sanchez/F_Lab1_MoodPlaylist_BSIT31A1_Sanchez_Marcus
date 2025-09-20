using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Services.Interfaces
{
    public interface IMoodService
    {
        Task<IEnumerable<Mood>> GetAllMoodsAsync();
        Task<Mood?> GetMoodByIdAsync(int id);
        Task<Mood?> GetMoodByNameAsync(string name);
        Task<IEnumerable<Mood>> GetMoodsWithSongCountAsync();
        Task<IEnumerable<Mood>> GetMoodsWithPlaylistCountAsync();
        Task<Mood> CreateMoodAsync(Mood mood);
        Task<Mood> UpdateMoodAsync(Mood mood);
        Task<bool> DeleteMoodAsync(int id);
        Task<bool> MoodExistsAsync(int id);
    }
}
