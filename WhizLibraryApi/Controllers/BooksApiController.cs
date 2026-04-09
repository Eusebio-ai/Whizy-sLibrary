using Microsoft.AspNetCore.Mvc;
using WhizLibraryApi.Models;
using WhizLibraryApi.Services;

namespace WhizLibraryApi.Controllers
{
[ApiController]
    [Route("api/[controller]")]
    public class BooksApiController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksApiController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _service.GetAllAsync();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(Book book)
        {
            await _service.AddAsync(book);
            return Ok("Book added");
        }
    }
}
