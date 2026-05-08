namespace DigitalLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public string PdfUrl { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int Views { get; set; }
        public bool IsNew { get; set; }  // Новинка или нет
        public List<string> Quotes { get; set; } = new();  // Цитаты из книги
        public List<Review> Reviews { get; set; } = new();
    }

    public class Review
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string UserName { get; set; } = "Гость";
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}