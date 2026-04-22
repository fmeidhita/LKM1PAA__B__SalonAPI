using Microsoft.EntityFrameworkCore;
using SalonAPI.Models;

namespace SalonAPI.Context
{
    public class BookingContext : DbContext
    {
        public BookingContext(DbContextOptions<BookingContext> options) : base(options)
        {
        }
        public DbSet<Booking> booking { get; set; }
        public DbSet<Users> users { get; set; }
        public DbSet<Stylist> stylist { get; set; }
    }
}