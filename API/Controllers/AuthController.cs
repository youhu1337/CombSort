using CombSort.API.Data;
using CombSort.API.Models;
using CombSort.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CombSort.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    // =========================
    // REGISTER
    // =========================
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { error = "Пустые данные" });
            }

            if (await _db.Users.AnyAsync(x => x.Username == dto.Username))
            {
                return BadRequest(new
                {
                    error = "Пользователь уже существует"
                });
            }

            var user = new User
            {
                Username = dto.Username,
                Password = dto.Password
            };

            _db.Users.Add(user);

            await _db.SaveChangesAsync();
            _db.History.Add(new HistoryItem
            {
                    UserId = user.Id,
                    Action = "Регистрация"
            });

await _db.SaveChangesAsync();

            var token = _jwt.Generate(user.Id);

            return Ok(new
            {
                token,
                message = "Регистрация успешна"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message,
                inner = ex.InnerException?.Message
            });
        }
    }

    // =========================
    // LOGIN
    // =========================
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var user = await _db.Users.FirstOrDefaultAsync(x =>
                x.Username == dto.Username &&
                x.Password == dto.Password);

            if (user == null)
            {
                return BadRequest(new
                {
                    error = "Неверный логин или пароль"
                });
            }

            var token = _jwt.Generate(user.Id);
            _db.History.Add(new HistoryItem
{
    UserId = user.Id,
    Action = "Вход в систему"
});

await _db.SaveChangesAsync();

            return Ok(new
            {
                token,
                message = "Вход выполнен"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message,
                inner = ex.InnerException?.Message
            });
        }
    }

    // =========================
    // CHANGE PASSWORD
    // =========================
    [HttpPatch("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordDto dto)
    {
        var id = User.FindFirstValue("id");

        if (!int.TryParse(id, out var userId))
            return Unauthorized();

        var user = await _db.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
            return NotFound();

        if (user.Password != dto.OldPassword)
        {
            return BadRequest(new
            {
                error = "Неверный старый пароль"
            });
        }

        user.Password = dto.NewPassword;

        _db.History.Add(new HistoryItem
        {
            UserId = userId,
            Action = "Смена пароля"
        });

        await _db.SaveChangesAsync();

        var newToken = _jwt.Generate(user.Id);

        return Ok(new
        {
            token = newToken,
            message = "Пароль изменён"
        });
    }
}

// =========================
// DTO
// =========================
public class ChangePasswordDto
{
    public string OldPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
}