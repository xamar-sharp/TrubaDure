using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrubaDure.Models
{
    public class MusicOrVideoDTO
    {
        public IFormFile FileData { get; set; }
        public IFormFile IconData { get; set; }
        public bool IsVideo { get; set; }
        [MaxLength(200,ErrorMessage ="Invalid length")]
        public string Description { get; set; }
        [MaxLength(200, ErrorMessage = "Invalid length")]
        public string IconAlt { get; set; }
    }
}
