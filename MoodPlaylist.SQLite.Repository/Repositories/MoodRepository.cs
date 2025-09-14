using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository.Data;
using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Repositories
{
    public class MoodRepository : Repository<Mood>, IMoodRepository
    {
        public MoodRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Mood?> GetMoodByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(m => m.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Mood>> GetMoodsWithSongCountAsync()
        {
            return await _dbSet
                .Include(m => m.Songs)
                .ToListAsync();
        }

        public async Task<IEnumerable<Mood>> GetMoodsWithPlaylistCountAsync()
        {
            return await _dbSet
                .Include(m => m.Playlists)
                .ToListAsync();
        }
    }
}
