using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;
using MoodPlaylist.SQLite.Services.Interfaces;

namespace MoodPlaylist.SQLite.Services.Services
{
    public class PlaylistService : IPlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;

        public PlaylistService(IPlaylistRepository playlistRepository)
        {
            _playlistRepository = playlistRepository;
        }

        public async Task<IEnumerable<Playlist>> GetAllPlaylistsAsync()
        {
            return await _playlistRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Playlist>> GetPublicPlaylistsAsync()
        {
            return await _playlistRepository.GetPublicPlaylistsAsync();
        }

        public async Task<IEnumerable<Playlist>> GetPlaylistsByMoodAsync(int moodId)
        {
            return await _playlistRepository.GetPlaylistsByMoodAsync(moodId);
        }

        public async Task<Playlist?> GetPlaylistByIdAsync(int id)
        {
            return await _playlistRepository.GetByIdAsync(id);
        }

        public async Task<Playlist?> GetPlaylistWithSongsAsync(int id)
        {
            return await _playlistRepository.GetPlaylistWithSongsAsync(id);
        }

        public async Task<Playlist> CreatePlaylistAsync(Playlist playlist)
        {
            if (string.IsNullOrWhiteSpace(playlist.Name))
                throw new ArgumentException("Playlist name is required.");

            playlist.CreatedAt = DateTime.Now;
            playlist.UpdatedAt = DateTime.Now;

            return await _playlistRepository.AddAsync(playlist);
        }

        public async Task<Playlist> UpdatePlaylistAsync(Playlist playlist)
        {
            if (string.IsNullOrWhiteSpace(playlist.Name))
                throw new ArgumentException("Playlist name is required.");

            var existingPlaylist = await _playlistRepository.GetByIdAsync(playlist.Id);
            if (existingPlaylist == null)
                throw new ArgumentException("Playlist not found.");

            playlist.UpdatedAt = DateTime.Now;
            await _playlistRepository.UpdateAsync(playlist);
            return playlist;
        }

        public async Task<bool> DeletePlaylistAsync(int id)
        {
            var playlist = await _playlistRepository.GetByIdAsync(id);
            if (playlist == null)
                return false;

            await _playlistRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> AddSongToPlaylistAsync(int playlistId, int songId)
        {
            var playlist = await _playlistRepository.GetPlaylistWithSongsAsync(playlistId);
            if (playlist == null)
                return false;

            // Check if song is already in the playlist
            if (playlist.PlaylistSongs.Any(ps => ps.SongId == songId))
                return false; // Song already in playlist

            // Get the next order number
            var nextOrder = playlist.PlaylistSongs.Count > 0 
                ? playlist.PlaylistSongs.Max(ps => ps.Order) + 1 
                : 1;

            await _playlistRepository.AddSongToPlaylistAsync(playlistId, songId, nextOrder);

            // Update playlist modified time
            playlist.UpdatedAt = DateTime.Now;
            await _playlistRepository.UpdateAsync(playlist);

            return true;
        }

        public async Task<bool> RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            var playlist = await _playlistRepository.GetByIdAsync(playlistId);
            if (playlist == null)
                return false;

            await _playlistRepository.RemoveSongFromPlaylistAsync(playlistId, songId);

            // Update playlist modified time
            playlist.UpdatedAt = DateTime.Now;
            await _playlistRepository.UpdateAsync(playlist);

            return true;
        }

        public async Task<IEnumerable<Song>> GetPlaylistSongsAsync(int playlistId)
        {
            return await _playlistRepository.GetPlaylistSongsAsync(playlistId);
        }

        public async Task<bool> PlaylistExistsAsync(int id)
        {
            return await _playlistRepository.ExistsAsync(id);
        }
    }
}
