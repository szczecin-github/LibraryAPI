using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryMinimalAPI.Models
{
    public class Author
    {
        public int Id { get; set; }

        [MaxLength(255)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}