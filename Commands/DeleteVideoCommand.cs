using Microsoft.EntityFrameworkCore;
using TrubaDure.Models;
using TrubaDure.Services;

namespace TrubaDure.Commands
{
    public class DeleteVideoCommand
    {
        private readonly TrubaDBRepository _repos;
        private readonly IWebHostEnvironment _env;
        public DeleteVideoCommand(TrubaDBRepository repos, IWebHostEnvironment env)
        {
            _repos = repos;
            _env = env;
        }
        public async Task Execute(string videoName)
        {
            var obj = await _repos.Videos.FirstOrDefaultAsync(e => e.Name == videoName);
            if (obj is null)
            {
                return;
            }
            File.Delete(_env.WebRootPath + obj.VideoPath);
            _repos.Videos.Remove(obj);
            await _repos.SaveChangesAsync();
        }
    }
}
