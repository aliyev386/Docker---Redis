using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using TaskFlow.Models;

namespace TaskFlow.Services;

public interface ITaskCacheService
{
    Task<List<TaskItem>?> GetAllAsync();
    Task SetAllAsync(List<TaskItem> tasks);
    Task<TaskItem?> GetByIdAsync(int id);
    Task SetByIdAsync(TaskItem task);
    Task RemoveAllAsync();
    Task RemoveByIdAsync(int id);
}

public class TaskCacheService : ITaskCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<TaskCacheService> _logger;

    private const string ALL_KEY = "tasks:all";
    private static string IdKey(int id) => $"tasks:{id}";

    private static readonly DistributedCacheEntryOptions _opts = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public TaskCacheService(IDistributedCache cache, ILogger<TaskCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<TaskItem>?> GetAllAsync()
    {
        try
        {
            var json = await _cache.GetStringAsync(ALL_KEY);
            if (json is null) return null;
            _logger.LogInformation("[CACHE HIT] tasks:all");
            return JsonConvert.DeserializeObject<List<TaskItem>>(json);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] GetAll: {msg}", ex.Message);
            return null;
        }
    }

    public async Task SetAllAsync(List<TaskItem> tasks)
    {
        try
        {
            var json = JsonConvert.SerializeObject(tasks);
            await _cache.SetStringAsync(ALL_KEY, json, _opts);
            _logger.LogInformation("[CACHE SET] tasks:all ({count} items)", tasks.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] SetAll: {msg}", ex.Message);
        }
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        try
        {
            var json = await _cache.GetStringAsync(IdKey(id));
            if (json is null) return null;
            _logger.LogInformation("[CACHE HIT] tasks:{id}", id);
            return JsonConvert.DeserializeObject<TaskItem>(json);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] GetById: {msg}", ex.Message);
            return null;
        }
    }

    public async Task SetByIdAsync(TaskItem task)
    {
        try
        {
            var json = JsonConvert.SerializeObject(task);
            await _cache.SetStringAsync(IdKey(task.Id), json, _opts);
            _logger.LogInformation("[CACHE SET] tasks:{id}", task.Id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] SetById: {msg}", ex.Message);
        }
    }

    public async Task RemoveAllAsync()
    {
        try
        {
            await _cache.RemoveAsync(ALL_KEY);
            _logger.LogInformation("[CACHE INVALIDATE] tasks:all");
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] RemoveAll: {msg}", ex.Message);
        }
    }

    public async Task RemoveByIdAsync(int id)
    {
        try
        {
            await _cache.RemoveAsync(IdKey(id));
            _logger.LogInformation("[CACHE INVALIDATE] tasks:{id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[CACHE ERROR] RemoveById: {msg}", ex.Message);
        }
    }
}
