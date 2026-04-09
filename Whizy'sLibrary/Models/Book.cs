namespace Whizy_sLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public bool IsPremium { get; set; }

        public string? PdfPath { get; set; }
    }
}
