using Microsoft.EntityFrameworkCore;
using Whizy_sLibrary.Data;
using Whizy_sLibrary.Models;
using Whizy_sLibrary.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly EmailService _email;

    public BookService(AppDbContext context, EmailService email)
    {
        _context = context;
        _email = email;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Avoid hardcoding email — replace later with real users
        _email.SendEmail("admin@email.com", "New Book Added",
            $"New book added: {book.Title}");
    }

    public double GetAverageRating(int bookId)
    {
        return _context.Reviews
            .Where(r => r.BookId == bookId)
            .Select(r => (double?)r.Rating)
            .Average() ?? 0;
    }

    public List<Book> GetRecommendations(string userId)
    {
        return _context.Reviews
            .Include(r => r.Book)
            .Where(r => r.UserId == userId && r.Rating >= 4)
            .Select(r => r.Book)
            .Distinct()
            .ToList();
    }
}