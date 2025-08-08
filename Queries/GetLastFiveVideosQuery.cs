using Microsoft.EntityFrameworkCore;
using TrubaDure.Models;
using TrubaDure.Services;
namespace TrubaDure.Queries
{
    public class GetLastFiveVideosQuery
    {
        private readonly TrubaDBRepository _repos;
        public GetLastFiveVideosQuery(TrubaDBRepository repos)
        {
            _repos = repos;
        }
        public async Task<List<VideoModel>> Request()
        {
            return await _repos.Videos.OrderByDescending(s => s.CreatedAt).Take(5).ToListAsync();
        }
    }
}
