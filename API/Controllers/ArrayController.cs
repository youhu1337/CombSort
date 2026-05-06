using CombSort.API.Data;
using CombSort.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CombSort.API.Controllers;

[ApiController]
[Route("api/arrays")]
[Authorize]
public class ArrayController : ControllerBase
{
    private readonly AppDbContext _db;

    public ArrayController(AppDbContext db)
    {
        _db = db;
    }

    // =========================
    // USER ID FROM JWT
    // =========================
    private int UserId
    {
        get
        {
            var id = User.FindFirstValue("id");

            if (!int.TryParse(id, out var userId))
                throw new UnauthorizedAccessException();

            return userId;
        }
    }

    // =========================
    // CREATE ARRAY
    // =========================
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] int[] values)
    {
        var arr = new ArrayItem
        {
            UserId = UserId,
            Values = string.Join(",", values),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Arrays.Add(arr);

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = "Создал массив",
            Data = arr.Values
        });

        await _db.SaveChangesAsync();

        return Ok(arr);
    }

    // =========================
    // GET ALL ARRAYS
    // =========================
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var data = await _db.Arrays
            .Where(x => x.UserId == UserId)
            .ToListAsync();

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = "Получил все массивы"
        });

        await _db.SaveChangesAsync();

        return Ok(data);
    }

    // =========================
    // GET BY ID
    // =========================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Получил массив {id}"
        });

        await _db.SaveChangesAsync();

        return Ok(arr);
    }

    // =========================
    // DELETE ARRAY
    // =========================
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        _db.Arrays.Remove(arr);

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Удалил массив {id}"
        });

        await _db.SaveChangesAsync();

        return Ok();
    }

    // =========================
    // SLICE
    // =========================
    [HttpGet("{id:int}/slice")]
    public async Task<IActionResult> Slice(int id, int start, int end)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        var values = Parse(arr.Values);

        if (start < 0) start = 0;
        if (end >= values.Length) end = values.Length - 1;

        var res = values
            .Skip(start)
            .Take(end - start + 1)
            .ToArray();

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Срез массива {id}"
        });

        await _db.SaveChangesAsync();

        return Ok(res);
    }

    // =========================
    // SORT
    // =========================
    [HttpPost("{id:int}/sort")]
public async Task<IActionResult> Sort(int id)
{
    var arr = await _db.Arrays
        .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

    if (arr == null)
        return NotFound();

    var values = Parse(arr.Values);

    var original = values.ToArray();

    var watch = System.Diagnostics.Stopwatch.StartNew();

    var sorted = CombSort(values);

    watch.Stop();

    arr.Values = string.Join(",", sorted);
    arr.UpdatedAt = DateTime.UtcNow;

    _db.History.Add(new HistoryItem
    {
        UserId = UserId,
        Action = $"Отсортировал массив {id}"
    });

    await _db.SaveChangesAsync();

    return Ok(new
    {
        original,
        sorted,
        timeMs = watch.ElapsedMilliseconds
    });
}

    // =========================
    // PUSH FRONT
    // =========================
    [HttpPost("{id:int}/push-front")]
    public async Task<IActionResult> PushFront(int id, [FromBody] int value)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        var values = Parse(arr.Values).ToList();
        values.Insert(0, value);

        arr.Values = string.Join(",", values);
        arr.UpdatedAt = DateTime.UtcNow;

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Добавил {value} в начало массива {id}"
        });

        await _db.SaveChangesAsync();

        return Ok(arr);
    }

    // =========================
    // PUSH BACK
    // =========================
    [HttpPost("{id:int}/push-back")]
    public async Task<IActionResult> PushBack(int id, [FromBody] int value)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        var values = Parse(arr.Values).ToList();
        values.Add(value);

        arr.Values = string.Join(",", values);
        arr.UpdatedAt = DateTime.UtcNow;

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Добавил {value} в конец массива {id}"
        });

        await _db.SaveChangesAsync();

        return Ok(arr);
    }

    // =========================
    // INSERT
    // =========================
    [HttpPost("{id:int}/insert")]
    public async Task<IActionResult> Insert(int id, InsertDto dto)
    {
        var arr = await _db.Arrays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);

        if (arr == null) return NotFound();

        var values = Parse(arr.Values).ToList();

        if (dto.Index < 0) dto.Index = 0;
        if (dto.Index > values.Count) dto.Index = values.Count;

        values.Insert(dto.Index, dto.Value);

        arr.Values = string.Join(",", values);
        arr.UpdatedAt = DateTime.UtcNow;

        _db.History.Add(new HistoryItem
        {
            UserId = UserId,
            Action = $"Вставил {dto.Value} по индексу {dto.Index} в массив {id}"
        });

        await _db.SaveChangesAsync();

        return Ok(arr);
    }

    // =========================
    // GET HISTORY
    // =========================
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _db.History
            .Where(x => x.UserId == UserId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(history);
    }

    // =========================
    // DELETE HISTORY
    // =========================
    [HttpDelete("history")]
    public async Task<IActionResult> DeleteHistory()
    {
        var history = await _db.History
            .Where(x => x.UserId == UserId)
            .ToListAsync();

        _db.History.RemoveRange(history);

        await _db.SaveChangesAsync();

        return Ok(new { message = "История очищена" });
    }

    // =========================
    // PARSE
    // =========================
    private int[] Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Array.Empty<int>();

        return input
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();
    }

    // =========================
    // COMB SORT
    // =========================
    private int[] CombSort(int[] array)
    {
        double gap = array.Length;
        bool swapped = true;

        while (gap > 1 || swapped)
        {
            gap = Math.Floor(gap / 1.3);

            if (gap < 1)
                gap = 1;

            swapped = false;

            for (int i = 0; i + gap < array.Length; i++)
            {
                int j = i + (int)gap;

                if (array[i] > array[j])
                {
                    (array[i], array[j]) = (array[j], array[i]);
                    swapped = true;
                }
            }
        }

        return array;
    }
}

public class InsertDto
{
    public int Index { get; set; }
    public int Value { get; set; }
}