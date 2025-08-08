using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrubaDure.Models
{
    public class MusicModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string AudioPath { get; set; }
        public string IconPath { get; set; }
        public string IconAlt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
