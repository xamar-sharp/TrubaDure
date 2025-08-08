namespace TrubaDure.Models
{
    public class LastMusicAndVideoModel
    {
        public List<MusicModel> LastSongs { get; set; } = new List<MusicModel>(5);
        public List<VideoModel> LastVideos { get; set; } = new List<VideoModel>(5);
    }
}
