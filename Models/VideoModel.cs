using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrubaDure.Models
{
    public class VideoModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string VideoPath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
