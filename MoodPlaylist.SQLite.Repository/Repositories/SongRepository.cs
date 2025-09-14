using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository.Data;
using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Repositories
{
    public class SongRepository : Repository<Song>, ISongRepository
    {
        public SongRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Song>> GetAllAsync()
        {
            return await _dbSet
                .Include(s => s.Mood)
                .ToListAsync();
        }

        public override async Task<Song?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(s => s.Mood)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Song>> GetSongsByMoodAsync(int moodId)
        {
            return await _dbSet
                .Include(s => s.Mood)
                .Where(s => s.MoodId == moodId)
                .ToListAsync();
        }

        public async Task<Song?> GetSongByYouTubeUrlAsync(string youtubeUrl)
        {
            return await _dbSet
                .Include(s => s.Mood)
                .FirstOrDefaultAsync(s => s.YouTubeUrl == youtubeUrl);
        }

        public async Task<IEnumerable<Song>> SearchSongsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(s => s.Mood)
                .Where(s => s.Title.Contains(searchTerm) || 
                           (s.Artist != null && s.Artist.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<IEnumerable<Song>> GetRecentSongsAsync(int count = 10)
        {
            return await _dbSet
                .Include(s => s.Mood)
                .OrderByDescending(s => s.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
