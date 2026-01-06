using LibraryMinimalAPI.Models;

namespace LibraryMinimalAPI.DTOs
{
    public class CreateBook
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public int AuthorId { get; set; }
    }

    public class ShowBook
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public ShowAuthor? Author { get; set; }

        public ShowBook() { }
        public ShowBook(Book book)
        {
            Id = book.Id;
            Title = book.Title;
            Year = book.Year;
            if (book.Author != null)
            {
                Author = new ShowAuthor(book.Author);
            }
        }
    }
}