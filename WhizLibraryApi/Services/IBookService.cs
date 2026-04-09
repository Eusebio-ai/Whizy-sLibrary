using WhizLibraryApi.Models;

namespace WhizLibraryApi.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();
        Task AddAsync(Book book);
    }
}
