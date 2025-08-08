using TrubaDure.Models;
using TrubaDure.Services;

namespace TrubaDure.Commands
{
    public class CreateVideoCommand
    {
        private readonly TrubaDBRepository _repos;
        private readonly IWebHostEnvironment _env;
        public CreateVideoCommand(TrubaDBRepository repos,IWebHostEnvironment env)
        {
            _repos = repos;
            _env = env;
        }
        public async Task Execute(MusicOrVideoDTO video)
        {
            string videoPath = Path.Combine(Path.Combine(_env.WebRootPath,"files"), Path.GetFileNameWithoutExtension(video.FileData.FileName).Replace(".","_") + "_" + DateTime.Now.ToString().Replace(":", "_").Replace(".", "_") + Path.GetExtension(video.FileData.FileName)).Replace(" ", "");
            using Stream readStream = video.FileData.OpenReadStream();
            byte[] fileData = new byte[readStream.Length];
            await readStream.ReadAsync(fileData, 0, (int)readStream.Length);
            await File.WriteAllBytesAsync(videoPath, fileData);
            VideoModel video1 = new VideoModel() { VideoPath = videoPath.Split(new[] { "wwwroot" }, StringSplitOptions.None)[1]
                      .Replace('\\', '/'), Name = video.Description, CreatedAt = DateTime.Now };
            await _repos.Videos.AddAsync(video1);
            await _repos.SaveChangesAsync();
        }
    }
}
