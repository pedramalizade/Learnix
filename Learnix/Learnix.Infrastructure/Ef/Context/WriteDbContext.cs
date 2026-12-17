using Microsoft.EntityFrameworkCore;

namespace Learnix.Infrastructure.Ef.Context
{
    internal sealed class WriteDbContext : DbContext
    {
        public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
    }
}
