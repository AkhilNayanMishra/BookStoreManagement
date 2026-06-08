using Microsoft.EntityFrameworkCore;

namespace BookStoreManagement.Data
{
    public class BookStoreContext : DbContext
    {
        public BookStoreContext(DbContextOptions<BookStoreContext> options)
            : base(options)
        {
        }
    }
}