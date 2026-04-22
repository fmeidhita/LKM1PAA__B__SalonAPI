using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonAPI.Helpers;
using SalonAPI.Context;
using SalonAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly UsersContext _context;

    public UsersController(UsersContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.users
            .Where(x => x.deleted_at == null)
            .ToListAsync();

        return Ok(DBHelper.Success(data));
    }

    [HttpPost]
    public async Task<IActionResult> Post(Users user)
    {
        user.created_at = DateTime.UtcNow;
        user.updated_at = DateTime.UtcNow;
        user.deleted_at = null;

        _context.users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(DBHelper.Success(user));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var data = await _context.users
            .FirstOrDefaultAsync(x => x.id == id && x.deleted_at == null);

        if (data == null)
            return NotFound(DBHelper.Error("User tidak ditemukan"));

        return Ok(DBHelper.Success(data));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Users user)
    {
        var data = await _context.users
            .FirstOrDefaultAsync(x => x.id == id && x.deleted_at == null);

        if (data == null)
            return NotFound(DBHelper.Error("User tidak ditemukan"));

        data.nama = user.nama;
        data.no_hp = user.no_hp;
        data.updated_at = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            status = "success",
            message = "User berhasil diupdate",
            data = data
        });
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.users
            .FirstOrDefaultAsync(x => x.id == id && x.deleted_at == null);

        if (data == null)
            return NotFound(DBHelper.Error("User tidak ditemukan"));

        data.deleted_at = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            status = "success",
            message = "User berhasil dihapus"
        });
    }
}