using Microsoft.EntityFrameworkCore;
using MoodPlaylist.SQLite.Repository.Models;

namespace MoodPlaylist.SQLite.Repository.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Mood> Moods { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistSong> PlaylistSongs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Song>()
                .HasOne(s => s.Mood)
                .WithMany(m => m.Songs)
                .HasForeignKey(s => s.MoodId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Playlist>()
                .HasOne(p => p.Mood)
                .WithMany(m => m.Playlists)
                .HasForeignKey(p => p.MoodId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PlaylistSong>()
                .HasOne(ps => ps.Playlist)
                .WithMany(p => p.PlaylistSongs)
                .HasForeignKey(ps => ps.PlaylistId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PlaylistSong>()
                .HasOne(ps => ps.Song)
                .WithMany(s => s.PlaylistSongs)
                .HasForeignKey(ps => ps.SongId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure indexes
            modelBuilder.Entity<PlaylistSong>()
                .HasIndex(ps => new { ps.PlaylistId, ps.SongId })
                .IsUnique();

            // Seed data
            modelBuilder.Entity<Mood>().HasData(
                new Mood { Id = 1, Name = "Happy", Description = "Uplifting and joyful songs", ColorCode = "#FFD700", CreatedAt = new DateTime(2024, 1, 1) },
                new Mood { Id = 2, Name = "Sad", Description = "Melancholic and emotional songs", ColorCode = "#4169E1", CreatedAt = new DateTime(2024, 1, 1) },
                new Mood { Id = 3, Name = "Energetic", Description = "High-energy and motivational songs", ColorCode = "#FF4500", CreatedAt = new DateTime(2024, 1, 1) },
                new Mood { Id = 4, Name = "Relaxed", Description = "Calm and soothing songs", ColorCode = "#32CD32", CreatedAt = new DateTime(2024, 1, 1) },
                new Mood { Id = 5, Name = "Romantic", Description = "Love songs and romantic ballads", ColorCode = "#FF69B4", CreatedAt = new DateTime(2024, 1, 1) }
            );
        }
    }
}
