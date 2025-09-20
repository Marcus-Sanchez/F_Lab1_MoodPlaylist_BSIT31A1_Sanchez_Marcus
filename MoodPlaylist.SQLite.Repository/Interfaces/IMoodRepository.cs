using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Interfaces
{
    public interface IMoodRepository : IRepository<Mood>
    {
        Task<Mood?> GetMoodByNameAsync(string name);
        Task<IEnumerable<Mood>> GetMoodsWithSongCountAsync();
        Task<IEnumerable<Mood>> GetMoodsWithPlaylistCountAsync();
    }
}
