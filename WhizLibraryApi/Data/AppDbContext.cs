using Microsoft.EntityFrameworkCore;
using WhizLibraryApi.Models;

namespace WhizLibraryApi.Data
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions options) : base(options)
            {
            }

            public DbSet<Book> Books { get; set; }
        }
    }
