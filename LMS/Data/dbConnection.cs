using LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data
{
    public class dbConnection:DbContext
    {
        public dbConnection(DbContextOptions<dbConnection> options):base(options) 
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<BookCategory> BooksCategories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<UserType>().HaveConversion<string>();
            configurationBuilder.Properties<AccountStatus>().HaveConversion<string>();

        }
    }
}
