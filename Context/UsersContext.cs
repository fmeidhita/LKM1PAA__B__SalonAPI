using Microsoft.EntityFrameworkCore;
using SalonAPI.Models;

namespace SalonAPI.Context
{
    public class UsersContext : DbContext
    {
        public UsersContext(DbContextOptions<UsersContext> options) : base(options)
        {
        }

        public DbSet<Users> users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .HasQueryFilter(x => x.deleted_at == null);
        }
    }
}