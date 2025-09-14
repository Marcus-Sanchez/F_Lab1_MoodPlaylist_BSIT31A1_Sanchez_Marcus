using System.ComponentModel.DataAnnotations;

namespace MoodPlaylist.SQLite.Repository.Models
{
    public class Mood
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(7)]
        public string ColorCode { get; set; } = "#000000"; // Hex color for UI

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
        public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
    }
}
