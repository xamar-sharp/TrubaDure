using Microsoft.EntityFrameworkCore;
using TrubaDure.Models;
using TrubaDure.Services;

namespace TrubaDure.Queries
{
    public class GetLastFiveSongsQuery
    {
        private readonly TrubaDBRepository _repos;
        public GetLastFiveSongsQuery(TrubaDBRepository repos)
        {
            _repos = repos;
        }
        public async Task<List<MusicModel>> Request()
        {
            return await _repos.Songs.OrderByDescending(s => s.CreatedAt).Take(5).ToListAsync();
        }
    }
}
