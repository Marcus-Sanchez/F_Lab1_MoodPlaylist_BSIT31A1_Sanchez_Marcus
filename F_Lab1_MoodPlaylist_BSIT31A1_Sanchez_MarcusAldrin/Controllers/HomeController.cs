using System.Diagnostics;
using F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin.Models;
using Microsoft.AspNetCore.Mvc;
using MoodPlaylist.SQLite.Services.Interfaces;

namespace F_Lab1_MoodPlaylist_BSIT31A1_Sanchez_MarcusAldrin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMoodService _moodService;
        private readonly ISongService _songService;
        private readonly IPlaylistService _playlistService;

        public HomeController(ILogger<HomeController> logger, 
            IMoodService moodService, 
            ISongService songService, 
            IPlaylistService playlistService)
        {
            _logger = logger;
            _moodService = moodService;
            _songService = songService;
            _playlistService = playlistService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MoodCount = (await _moodService.GetAllMoodsAsync()).Count();
            ViewBag.SongCount = (await _songService.GetAllSongsAsync()).Count();
            ViewBag.PlaylistCount = (await _playlistService.GetAllPlaylistsAsync()).Count();
            ViewBag.RecentSongs = await _songService.GetRecentSongsAsync(5);
            ViewBag.Moods = await _moodService.GetAllMoodsAsync();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
