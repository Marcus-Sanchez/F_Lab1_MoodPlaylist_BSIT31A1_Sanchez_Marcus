using MoodPlaylist.SQLite.Repository.Interfaces;
using MoodPlaylist.SQLite.Repository.Models;
using MoodPlaylist.SQLite.Services.Interfaces;

namespace MoodPlaylist.SQLite.Services.Services
{
    public class MoodService : IMoodService
    {
        private readonly IMoodRepository _moodRepository;

        public MoodService(IMoodRepository moodRepository)
        {
            _moodRepository = moodRepository;
        }

        public async Task<IEnumerable<Mood>> GetAllMoodsAsync()
        {
            return await _moodRepository.GetAllAsync();
        }

        public async Task<Mood?> GetMoodByIdAsync(int id)
        {
            return await _moodRepository.GetByIdAsync(id);
        }

        public async Task<Mood?> GetMoodByNameAsync(string name)
        {
            return await _moodRepository.GetMoodByNameAsync(name);
        }

        public async Task<IEnumerable<Mood>> GetMoodsWithSongCountAsync()
        {
            return await _moodRepository.GetMoodsWithSongCountAsync();
        }

        public async Task<IEnumerable<Mood>> GetMoodsWithPlaylistCountAsync()
        {
            return await _moodRepository.GetMoodsWithPlaylistCountAsync();
        }

        public async Task<Mood> CreateMoodAsync(Mood mood)
        {
            if (string.IsNullOrWhiteSpace(mood.Name))
                throw new ArgumentException("Mood name is required.");

            var existingMood = await _moodRepository.GetMoodByNameAsync(mood.Name);
            if (existingMood != null)
                throw new InvalidOperationException($"A mood with the name '{mood.Name}' already exists.");

            mood.CreatedAt = DateTime.Now;
            return await _moodRepository.AddAsync(mood);
        }

        public async Task<Mood> UpdateMoodAsync(Mood mood)
        {
            if (string.IsNullOrWhiteSpace(mood.Name))
                throw new ArgumentException("Mood name is required.");

            var existingMood = await _moodRepository.GetByIdAsync(mood.Id);
            if (existingMood == null)
                throw new ArgumentException("Mood not found.");

            // Check if another mood has the same name
            var moodWithSameName = await _moodRepository.GetMoodByNameAsync(mood.Name);
            if (moodWithSameName != null && moodWithSameName.Id != mood.Id)
                throw new InvalidOperationException($"A mood with the name '{mood.Name}' already exists.");

            await _moodRepository.UpdateAsync(mood);
            return mood;
        }

        public async Task<bool> DeleteMoodAsync(int id)
        {
            var mood = await _moodRepository.GetByIdAsync(id);
            if (mood == null)
                return false;

            await _moodRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> MoodExistsAsync(int id)
        {
            return await _moodRepository.ExistsAsync(id);
        }
    }
}
