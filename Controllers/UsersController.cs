using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApiCrud.DTO.Users;
using UsersApiCrud.Models;
using UsersApiCrud.Data;
using static BCrypt.Net.BCrypt;

namespace UsersApiCrud.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }


    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto payload)
    {
        var user = new User
        {
            Name = payload.Name,
            Email = payload.Email,
            Password = HashPassword(payload.Password),
            Age = payload.Age
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        var users = await _context.Users.Select(user => new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age  
        }).ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _context.Users.Select(user => new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age  
        }).FirstOrDefaultAsync(user => user.Id == id);

        if (user == null) return NotFound();

        return Ok(user);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, UpdateUserDto payload)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null) return NotFound();


        if (payload.Name != null) user.Name = payload.Name;
        if (payload.Email != null) user.Email = payload.Email;
        if (payload.Age.HasValue) user.Age = payload.Age.Value;

        await _context.SaveChangesAsync();

        return new UserDto {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age  
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null) return NotFound();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}