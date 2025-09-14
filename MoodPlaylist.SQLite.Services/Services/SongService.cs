using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;
using MoodPlaylist.SQLite.Services.Interfaces;
using System.Text.RegularExpressions;

namespace MoodPlaylist.SQLite.Services.Services
{
    public class SongService : ISongService
    {
        private readonly ISongRepository _songRepository;

        public SongService(ISongRepository songRepository)
        {
            _songRepository = songRepository;
        }

        public async Task<IEnumerable<Song>> GetAllSongsAsync()
        {
            return await _songRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Song>> GetSongsByMoodAsync(int moodId)
        {
            return await _songRepository.GetSongsByMoodAsync(moodId);
        }

        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await _songRepository.GetByIdAsync(id);
        }

        public async Task<Song?> GetSongByYouTubeUrlAsync(string youtubeUrl)
        {
            return await _songRepository.GetSongByYouTubeUrlAsync(youtubeUrl);
        }

        public async Task<IEnumerable<Song>> SearchSongsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Song>();

            return await _songRepository.SearchSongsAsync(searchTerm);
        }

        public async Task<IEnumerable<Song>> GetRecentSongsAsync(int count = 10)
        {
            return await _songRepository.GetRecentSongsAsync(count);
        }

        public async Task<Song> CreateSongAsync(Song song)
        {
            if (string.IsNullOrWhiteSpace(song.Title))
                throw new ArgumentException("Song title is required.");

            if (string.IsNullOrWhiteSpace(song.YouTubeUrl))
                throw new ArgumentException("YouTube URL is required.");

            if (!await IsValidYouTubeUrlAsync(song.YouTubeUrl))
                throw new ArgumentException("Invalid YouTube URL format.");

            // Check if song with same YouTube URL already exists
            var existingSong = await _songRepository.GetSongByYouTubeUrlAsync(song.YouTubeUrl);
            if (existingSong != null)
                throw new InvalidOperationException("A song with this YouTube URL already exists.");

            song.CreatedAt = DateTime.Now;
            return await _songRepository.AddAsync(song);
        }

        public async Task<Song> UpdateSongAsync(Song song)
        {
            if (string.IsNullOrWhiteSpace(song.Title))
                throw new ArgumentException("Song title is required.");

            if (string.IsNullOrWhiteSpace(song.YouTubeUrl))
                throw new ArgumentException("YouTube URL is required.");

            if (!await IsValidYouTubeUrlAsync(song.YouTubeUrl))
                throw new ArgumentException("Invalid YouTube URL format.");

            var existingSong = await _songRepository.GetByIdAsync(song.Id);
            if (existingSong == null)
                throw new ArgumentException("Song not found.");

            // Check if another song has the same YouTube URL
            var songWithSameUrl = await _songRepository.GetSongByYouTubeUrlAsync(song.YouTubeUrl);
            if (songWithSameUrl != null && songWithSameUrl.Id != song.Id)
                throw new InvalidOperationException("A song with this YouTube URL already exists.");

            await _songRepository.UpdateAsync(song);
            return song;
        }

        public async Task<bool> DeleteSongAsync(int id)
        {
            var song = await _songRepository.GetByIdAsync(id);
            if (song == null)
                return false;

            await _songRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> SongExistsAsync(int id)
        {
            return await _songRepository.ExistsAsync(id);
        }

        public async Task<string> ExtractYouTubeVideoIdAsync(string youtubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youtubeUrl))
                return string.Empty;

            // Regular expression to match YouTube video IDs
            var regexPatterns = new[]
            {
                @"(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([^&\n?#]+)",
                @"youtube\.com\/v\/([^&\n?#]+)",
                @"youtube\.com\/user\/.*#p\/u\/\d+\/([^&\n?#]+)",
                @"youtube\.com\/ytscreeningroom\?v=([^&\n?#]+)"
            };

            foreach (var pattern in regexPatterns)
            {
                var match = Regex.Match(youtubeUrl, pattern);
                if (match.Success)
                {
                    return await Task.FromResult(match.Groups[1].Value);
                }
            }

            return await Task.FromResult(string.Empty);
        }

        public async Task<bool> IsValidYouTubeUrlAsync(string youtubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youtubeUrl))
                return false;

            var videoId = await ExtractYouTubeVideoIdAsync(youtubeUrl);
            return !string.IsNullOrEmpty(videoId);
        }
    }
}
