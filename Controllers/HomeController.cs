using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrubaDure.Models;
using TrubaDure.Queries;
using TrubaDure.Commands;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace TrubaDure.Controllers
{
    public class HomeController : Controller
    {
        private readonly CreateSongCommand _createSong;
        private readonly CreateVideoCommand _createVideo;
        private readonly DeleteSongCommand _deleteSong;
        private readonly DeleteVideoCommand _deleteVideo;
        private readonly GetLastFiveSongsQuery _getLastFiveSongs;
        private readonly GetLastFiveVideosQuery _getLastFiveVideos;
        private readonly GetSongsByPatternQuery _getSongsByPattern;
        private readonly GetVideosByPatternQuery _getVideosByPattern;
        public HomeController(CreateSongCommand createSong, CreateVideoCommand createVideo, DeleteSongCommand deleteSong,
            DeleteVideoCommand deleteVideo, GetLastFiveSongsQuery getLastFiveSongs, GetLastFiveVideosQuery getLastFiveVideos,
            GetSongsByPatternQuery getSongsByPattern, GetVideosByPatternQuery getVideosByPattern)//Commands And Queries here via Dependency Injection
        {
            _createSong = createSong;
            _createVideo = createVideo;
            _deleteSong = deleteSong;
            _deleteVideo = deleteVideo;
            _getLastFiveSongs = getLastFiveSongs;
            _getLastFiveVideos = getLastFiveVideos;
            _getSongsByPattern = getSongsByPattern;
            _getVideosByPattern = getVideosByPattern;
        }
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] string audioAndVideoName)//параметр - стартовый паттерн имени для поиска видео и песен
        {
            if (string.IsNullOrEmpty(audioAndVideoName))
            {
                //если параметры не указаны, то возвращаем последние 10 из всех видео/аудио, возвращается модель со свойствами-списками видео и аудио
                return View(new LastMusicAndVideoModel() { LastSongs = await _getLastFiveSongs.Request(), LastVideos = await _getLastFiveVideos.Request() });
            }
            else
            {
                return View(new LastMusicAndVideoModel() { LastSongs = await _getSongsByPattern.Request(audioAndVideoName), LastVideos = await _getVideosByPattern.Request(audioAndVideoName) });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Index([FromForm] string audioOrVideoName, [FromForm] bool isVideo = false)
        {
            if (isVideo)
            {
                await _deleteVideo.Execute(audioOrVideoName);
            }
            else
            {
                await _deleteSong.Execute(audioOrVideoName);
            }
            //удаляем и возвращаем то же представление
            return View(new LastMusicAndVideoModel() { LastSongs = await _getLastFiveSongs.Request(), LastVideos = await _getLastFiveVideos.Request() });
        }
        [HttpGet]
        public IActionResult Post()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] MusicOrVideoDTO dto)
        {
            if (dto.IsVideo)
            {
                await _createVideo.Execute(dto);
            }
            else
            {
                await _createSong.Execute(dto);
            }
            return View("Index", new LastMusicAndVideoModel() { LastSongs = await _getLastFiveSongs.Request(), LastVideos = await _getLastFiveVideos.Request() });
        }
    }
}
