using Microsoft.EntityFrameworkCore;
using TrubaDure.Models;
using TrubaDure.Services;

namespace TrubaDure.Commands
{
    public class DeleteSongCommand
    {
        private readonly TrubaDBRepository _repos;
        private readonly IWebHostEnvironment _env;
        public DeleteSongCommand(TrubaDBRepository repos, IWebHostEnvironment env)
        {
            _repos = repos;
            _env = env;
        }
        public async Task Execute(string songName)
        {
            var obj = await _repos.Songs.FirstOrDefaultAsync(e => e.Name == songName);
            if (obj is null)
            {
                return;
            }
            File.Delete(_env.WebRootPath+ obj.AudioPath);
            _repos.Songs.Remove(obj);
            await _repos.SaveChangesAsync();
        }
    }
}
