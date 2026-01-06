using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryMinimalAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [MaxLength(255)]
        [Required]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        [JsonIgnore]
        public ICollection<Copy> Copies { get; set; } = new List<Copy>();
    }
}