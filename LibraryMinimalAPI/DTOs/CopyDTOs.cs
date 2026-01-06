using LibraryMinimalAPI.Models;

namespace LibraryMinimalAPI.DTOs
{
    public class CreateCopy
    {
        public int BookId { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public class ShowCopy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public bool IsAvailable { get; set; }

        public ShowCopy() { }
        public ShowCopy(Copy copy)
        {
            Id = copy.Id;
            BookId = copy.BookId;
            IsAvailable = copy.IsAvailable;
        }
    }
}