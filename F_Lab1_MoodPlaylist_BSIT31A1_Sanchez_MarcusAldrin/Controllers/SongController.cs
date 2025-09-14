using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MoodPlaylist.SQLite.Repository.Models;
using MoodPlaylist.SQLite.Services.Interfaces;

namespace F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin.Controllers
{
    public class SongController : Controller
    {
        private readonly ISongService _songService;
        private readonly IMoodService _moodService;

        public SongController(ISongService songService, IMoodService moodService)
        {
            _songService = songService;
            _moodService = moodService;
        }

        // GET: Song
        public async Task<IActionResult> Index(string searchTerm, int? moodId)
        {
            IEnumerable<Song> songs;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                songs = await _songService.SearchSongsAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else if (moodId.HasValue)
            {
                songs = await _songService.GetSongsByMoodAsync(moodId.Value);
                ViewBag.SelectedMoodId = moodId.Value;
            }
            else
            {
                songs = await _songService.GetAllSongsAsync();
            }

            await PopulateViewBags();
            return View(songs);
        }

        // GET: Song/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var song = await _songService.GetSongByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }
            return View(song);
        }

        // GET: Song/Create
        public async Task<IActionResult> Create()
        {
            await PopulateViewBags();
            return View();
        }

        // POST: Song/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Song song)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _songService.CreateSongAsync(song);
                    TempData["Success"] = "Song created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateViewBags();
            return View(song);
        }

        // GET: Song/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var song = await _songService.GetSongByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }
            await PopulateViewBags();
            return View(song);
        }

        // POST: Song/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Song song)
        {
            if (id != song.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _songService.UpdateSongAsync(song);
                    TempData["Success"] = "Song updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await PopulateViewBags();
            return View(song);
        }

        // GET: Song/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var song = await _songService.GetSongByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }
            return View(song);
        }

        // POST: Song/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _songService.DeleteSongAsync(id);
            if (success)
            {
                TempData["Success"] = "Song deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete song.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Song/Recent
        public async Task<IActionResult> Recent()
        {
            var songs = await _songService.GetRecentSongsAsync();
            return View(songs);
        }

        private async Task PopulateViewBags()
        {
            var moods = await _moodService.GetAllMoodsAsync();
            ViewBag.MoodId = new SelectList(moods, "Id", "Name");
            ViewBag.MoodsForFilter = new SelectList(moods, "Id", "Name");
        }
    }
}
