using TrubaDure.Models;
using TrubaDure.Services;
using Microsoft.EntityFrameworkCore;
namespace TrubaDure.Queries
{
    public class GetVideosByPatternQuery
    {
        private readonly TrubaDBRepository _repos;
        public GetVideosByPatternQuery(TrubaDBRepository repos)
        {
            _repos = repos;
        }
        public async Task<List<VideoModel>> Request(string pattern)
        {
            return await _repos.Videos.Where(e=>e.Name.StartsWith(pattern)).ToListAsync();//ПРОВЕРИТЬ
        }
    }
}
