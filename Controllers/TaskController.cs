using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

public class TaskController : Controller
{
    private readonly AppDbContext _db;
    private readonly ITaskCacheService _cache;

    public TaskController(AppDbContext db, ITaskCacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    // GET: /Task
    public async Task<IActionResult> Index(string? search, string? status, string? priority)
    {
        // Statistika üçün həmişə DB-dən
        ViewBag.TotalCount    = await _db.Tasks.CountAsync();
        ViewBag.DoneCount     = await _db.Tasks.CountAsync(t => t.Status == Models.TaskStatus.Tamamlandi);
        ViewBag.InProgressCount = await _db.Tasks.CountAsync(t => t.Status == Models.TaskStatus.DavamEdir);
        ViewBag.WaitingCount  = await _db.Tasks.CountAsync(t => t.Status == Models.TaskStatus.Gozleyir);
        ViewBag.Search   = search;
        ViewBag.Status   = status;
        ViewBag.Priority = priority;

        bool isFiltered = !string.IsNullOrEmpty(search) || !string.IsNullOrEmpty(status) || !string.IsNullOrEmpty(priority);
        List<TaskItem> tasks;

        if (!isFiltered)
        {
            // Filter yoxdursa — cache yoxla
            tasks = await _cache.GetAllAsync() ?? await FetchAndCacheAll();
        }
        else
        {
            var query = _db.Tasks.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Title.Contains(search) ||
                                         (t.Description != null && t.Description.Contains(search)) ||
                                         (t.Assignee    != null && t.Assignee.Contains(search)));
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<Models.TaskStatus>(status, out var s))
                query = query.Where(t => t.Status == s);
            if (!string.IsNullOrWhiteSpace(priority) && Enum.TryParse<Priority>(priority, out var p))
                query = query.Where(t => t.Priority == p);
            tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        return View(tasks);
    }

    private async Task<List<TaskItem>> FetchAndCacheAll()
    {
        var list = await _db.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
        await _cache.SetAllAsync(list);
        return list;
    }

    // GET: /Task/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var task = await _cache.GetByIdAsync(id);
        if (task is null)
        {
            task = await _db.Tasks.FindAsync(id);
            if (task is null) return NotFound();
            await _cache.SetByIdAsync(task);
        }
        return View(task);
    }

    // GET: /Task/Create
    public IActionResult Create() => View(new TaskItem());

    // POST: /Task/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItem task)
    {
        if (!ModelState.IsValid) return View(task);
        task.CreatedAt = DateTime.Now;
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await _cache.RemoveAllAsync();
        TempData["Success"] = $"'{task.Title}' tapşırığı uğurla əlavə edildi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Task/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    // POST: /Task/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskItem task)
    {
        if (id != task.Id) return BadRequest();
        if (!ModelState.IsValid) return View(task);
        try
        {
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync();
            await _cache.RemoveAllAsync();
            await _cache.RemoveByIdAsync(id);
            TempData["Success"] = $"'{task.Title}' tapşırığı yeniləndi.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Tasks.AnyAsync(t => t.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: /Task/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    // POST: /Task/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is not null)
        {
            string title = task.Title;
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            await _cache.RemoveAllAsync();
            await _cache.RemoveByIdAsync(id);
            TempData["Success"] = $"'{title}' tapşırığı silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Task/ToggleStatus/5
    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        task.Status = task.Status switch
        {
            Models.TaskStatus.Gozleyir   => Models.TaskStatus.DavamEdir,
            Models.TaskStatus.DavamEdir  => Models.TaskStatus.Tamamlandi,
            _                            => Models.TaskStatus.Gozleyir
        };
        await _db.SaveChangesAsync();
        await _cache.RemoveAllAsync();
        await _cache.RemoveByIdAsync(id);
        return Ok(new { status = task.Status.ToString() });
    }
}
