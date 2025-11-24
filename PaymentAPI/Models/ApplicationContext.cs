using Microsoft.EntityFrameworkCore;

namespace PaymentAPI.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) 
        {

        }

        public DbSet<T1> Students { get; set; }
    }
}
