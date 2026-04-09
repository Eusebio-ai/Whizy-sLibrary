using Whizy_sLibrary.Models;

namespace Whizy_sLibrary.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();
        Task AddAsync(Book book);
    }
}
