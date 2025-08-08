using TrubaDure.Models;
using TrubaDure.Services;
using Microsoft.EntityFrameworkCore;
namespace TrubaDure.Queries
{
    public class GetSongsByPatternQuery
    {
        private readonly TrubaDBRepository _repos;
        public GetSongsByPatternQuery(TrubaDBRepository repos)
        {
            _repos = repos;
        }
        public async Task<List<MusicModel>> Request(string pattern)
        {
            return await _repos.Songs.Where(e => e.Name.StartsWith(pattern)).ToListAsync();
        }
    }
}
