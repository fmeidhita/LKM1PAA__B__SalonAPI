using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonAPI.Context;
using SalonAPI.Helpers;
using SalonAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class BookingController : ControllerBase
{
    private readonly BookingContext _context;

    public BookingController(BookingContext context)
    {
        _context = context;
    }

    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.booking
            .Include(x => x.User)
            .Include(x => x.Stylist)
            .Where(x => x.User.deleted_at == null) 
            .Select(x => new
            {
                id_booking = x.id,
                nama_user = x.User.nama,
                nama_stylist = x.Stylist.nama,
                tanggal = x.tanggal,
                jam = x.jam
            })
            .ToListAsync();

        return Ok(DBHelper.Success(data));
    }

   
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Booking booking)
    {
        var user = await _context.users
            .FirstOrDefaultAsync(x => x.id == booking.user_id && x.deleted_at == null);

        if (user == null)
            return NotFound(DBHelper.Error("User tidak ditemukan"));


        var stylist = await _context.stylist
            .FirstOrDefaultAsync(x => x.id == booking.stylist_id);

        if (stylist == null)
            return NotFound(DBHelper.Error("Stylist tidak ditemukan"));

        booking.created_at = DateTime.UtcNow;
        booking.updated_at = DateTime.UtcNow;

        _context.booking.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(DBHelper.Success(new
        {
            id_booking = booking.id,
            tanggal = booking.tanggal,
            jam = booking.jam,
            nama_user = user.nama,
            nama_stylist = stylist.nama
        }));
    }
}