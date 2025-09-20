using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository.Data;
using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Repositories
{
    public class PlaylistRepository : Repository<Playlist>, IPlaylistRepository
    {
        public PlaylistRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Playlist>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Mood)
                .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                .ToListAsync();
        }

        public override async Task<Playlist?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Mood)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId)
        {
            return await _dbSet
                .Include(p => p.Mood)
                .Where(p => p.MoodId == moodId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Playlist>> GetPublicPlaylistsAsync()
        {
            return await _dbSet
                .Include(p => p.Mood)
                .Where(p => p.IsPublic)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistWithSongsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Mood)
                .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                .ThenInclude(s => s.Mood)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddSongToPlaylistAsync(int playlistId, int songId, int order)
        {
            var playlistSong = new PlaylistSong
            {
                PlaylistId = playlistId,
                SongId = songId,
                Order = order,
                AddedAt = DateTime.Now
            };

            await _context.PlaylistSongs.AddAsync(playlistSong);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            var playlistSong = await _context.PlaylistSongs
                .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

            if (playlistSong != null)
            {
                _context.PlaylistSongs.Remove(playlistSong);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateSongOrderInPlaylistAsync(int playlistId, int songId, int newOrder)
        {
            var playlistSong = await _context.PlaylistSongs
                .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

            if (playlistSong != null)
            {
                playlistSong.Order = newOrder;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Song>> GetPlaylistSongsAsync(int playlistId)
        {
            return await _context.PlaylistSongs
                .Where(ps => ps.PlaylistId == playlistId)
                .Include(ps => ps.Song)
                .ThenInclude(s => s.Mood)
                .OrderBy(ps => ps.Order)
                .Select(ps => ps.Song)
                .ToListAsync();
        }
    }
}
