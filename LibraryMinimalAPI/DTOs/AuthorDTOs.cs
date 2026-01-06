using LibraryMinimalAPI.Models;
using System.Text.Json.Serialization;

namespace LibraryMinimalAPI.DTOs
{
    public class CreateAuthor
    {
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }
    }

    public class ShowAuthor
    {
        public int Id { get; set; }
        
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }
        
        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        public ShowAuthor() { }
        public ShowAuthor(Author author)
        {
            Id = author.Id;
            FirstName = author.FirstName;
            LastName = author.LastName;
        }
    }
}