using TrubaDure.Models;
using TrubaDure.Services;

namespace TrubaDure.Commands
{
    public class CreateSongCommand
    {
        private readonly TrubaDBRepository _repos;
        private readonly IWebHostEnvironment _env;
        public CreateSongCommand(TrubaDBRepository repos, IWebHostEnvironment env)
        {
            _repos = repos;
            _env = env;
        }
        public async Task Execute(MusicOrVideoDTO song)
        {

            string audioPath = Path.Combine(Path.Combine(_env.WebRootPath, "files"), Path.GetFileNameWithoutExtension(song.FileData.FileName).Replace(".", "_") + "_" + DateTime.Now.ToString().Replace(":", "_").Replace(".", "_") + Path.GetExtension(song.FileData.FileName)).Replace(" ", "").Replace("-","_");
            using Stream readStream = song.FileData.OpenReadStream();
            byte[] fileData = new byte[readStream.Length];
            await readStream.ReadAsync(fileData, 0, (int)readStream.Length);
            await File.WriteAllBytesAsync(audioPath, fileData);
            string iconPath = Path.Combine(Path.Combine(_env.WebRootPath, "files"), Path.GetFileNameWithoutExtension(song.IconData.FileName).Replace(".", "_") + "_" + DateTime.Now.ToString().Replace(":", "_").Replace(".","_") + Path.GetExtension(song.IconData.FileName)).Replace(" ", "").Replace("-","_");
            using Stream readStream2 = song.IconData.OpenReadStream();
            byte[] iconData = new byte[readStream2.Length];
            await readStream2.ReadAsync(iconData, 0, (int)readStream2.Length);
            await File.WriteAllBytesAsync(iconPath, iconData);
            MusicModel song1 = new MusicModel()
            {
                AudioPath = audioPath.Split(new[] { "wwwroot" }, StringSplitOptions.None)[1]
                      .Replace('\\', '/'),
                IconAlt = song.IconAlt,
                IconPath = iconPath.Split(new[] { "wwwroot" }, StringSplitOptions.None)[1]
                      .Replace('\\', '/'),
                Name = song.Description,
                CreatedAt = DateTime.Now
            };
            await _repos.Songs.AddAsync(song1);
            await _repos.SaveChangesAsync();
        }
    }
}
