using CombSort.API.Data;
using CombSort.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CombSort.API.Controllers;

[ApiController]
[Route("api/history")]
[Authorize]
public class HistoryController : ControllerBase
{
    private readonly AppDbContext _db;

    public HistoryController(AppDbContext db)
    {
        _db = db;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("id")!);

    // GET history
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var history = await _db.History
            .Where(x => x.UserId == UserId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(history);
    }

    // DELETE history
    [HttpDelete]
    public async Task<IActionResult> Delete()
    {
        var items = _db.History.Where(x => x.UserId == UserId);
        _db.History.RemoveRange(items);

        await _db.SaveChangesAsync();

        return Ok(new { message = "History cleared" });
    }
}