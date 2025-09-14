namespace MoodPlaylist.SQLite.Repository.Models
{
    public class PlaylistSong
    {
        public int Id { get; set; }

        // Foreign Keys
        public int PlaylistId { get; set; }
        public virtual Playlist Playlist { get; set; } = null!;

        public int SongId { get; set; }
        public virtual Song Song { get; set; } = null!;

        public int Order { get; set; } // Position in the playlist
        public DateTime AddedAt { get; set; } = DateTime.Now;
    }
}
