using System.ComponentModel.DataAnnotations;

namespace MoodPlaylist.SQLite.Repository.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Artist { get; set; }

        [Required]
        [Url]
        [StringLength(500)]
        public string YouTubeUrl { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Duration { get; set; }

        [StringLength(500)]
        public string? ThumbnailUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Keys
        public int? MoodId { get; set; }
        public virtual Mood? Mood { get; set; }

        // Navigation properties
        public virtual ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
    }
}
