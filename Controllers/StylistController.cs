using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonAPI.Context;
using SalonAPI.Helpers;

[Route("api/[controller]")]
[ApiController]
public class StylistController : ControllerBase
{
    private readonly StylistContext _context;

    public StylistController(StylistContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.stylist.ToListAsync();
        return Ok(DBHelper.Success(data));
    }
}