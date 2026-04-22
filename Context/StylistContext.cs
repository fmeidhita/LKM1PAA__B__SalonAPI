using Microsoft.EntityFrameworkCore;
using SalonAPI.Models;

namespace SalonAPI.Context
{
    public class StylistContext : DbContext
    {
        public StylistContext(DbContextOptions<StylistContext> options) : base(options) { }

        public DbSet<Stylist> stylist { get; set; }
    }
}