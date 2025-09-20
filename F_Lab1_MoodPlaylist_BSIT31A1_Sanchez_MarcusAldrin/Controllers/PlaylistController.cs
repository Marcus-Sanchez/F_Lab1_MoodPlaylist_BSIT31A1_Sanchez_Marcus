using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MoodPlaylist.SQLite.Repository.Models;
using MoodPlaylist.SQLite.Services.Interfaces;

namespace F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin.Controllers
{
    public class PlaylistController : Controller
    {
        private readonly IPlaylistService _playlistService;
        private readonly IMoodService _moodService;
        private readonly ISongService _songService;

        public PlaylistController(IPlaylistService playlistService, IMoodService moodService, ISongService songService)
        {
            _playlistService = playlistService;
            _moodService = moodService;
            _songService = songService;
        }

        // GET: Playlist
        public async Task<IActionResult> Index()
        {
            var playlists = await _playlistService.GetAllPlaylistsAsync();
            return View(playlists);
        }

        // GET: Playlist/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var playlist = await _playlistService.GetPlaylistWithSongsAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }
            return View(playlist);
        }

        // GET: Playlist/Create
        public async Task<IActionResult> Create()
        {
            await PopulateViewBags();
            return View();
        }

        // POST: Playlist/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Playlist playlist)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _playlistService.CreatePlaylistAsync(playlist);
                    TempData["Success"] = "Playlist created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateViewBags();
            return View(playlist);
        }

        // GET: Playlist/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }
            await PopulateViewBags();
            return View(playlist);
        }

        // POST: Playlist/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Playlist playlist)
        {
            if (id != playlist.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _playlistService.UpdatePlaylistAsync(playlist);
                    TempData["Success"] = "Playlist updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateViewBags();
            return View(playlist);
        }

        // GET: Playlist/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }
            return View(playlist);
        }

        // POST: Playlist/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _playlistService.DeletePlaylistAsync(id);
            if (success)
            {
                TempData["Success"] = "Playlist deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete playlist.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Playlist/AddSong
        [HttpPost]
        public async Task<IActionResult> AddSong(int playlistId, int songId)
        {
            var success = await _playlistService.AddSongToPlaylistAsync(playlistId, songId);
            if (success)
            {
                TempData["Success"] = "Song added to playlist successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to add song to playlist or song is already in the playlist.";
            }
            return RedirectToAction(nameof(Details), new { id = playlistId });
        }

        // POST: Playlist/RemoveSong
        [HttpPost]
        public async Task<IActionResult> RemoveSong(int playlistId, int songId)
        {
            var success = await _playlistService.RemoveSongFromPlaylistAsync(playlistId, songId);
            if (success)
            {
                TempData["Success"] = "Song removed from playlist successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to remove song from playlist.";
            }
            return RedirectToAction(nameof(Details), new { id = playlistId });
        }

        private async Task PopulateViewBags()
        {
            var moods = await _moodService.GetAllMoodsAsync();
            ViewBag.MoodId = new SelectList(moods, "Id", "Name");
        }
    }
}
