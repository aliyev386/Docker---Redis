using Microsoft.EntityFrameworkCore;
using TaskFlow.Models;

namespace TaskFlow.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "API endpoint-lərini yaz",
                Description = "REST API üçün CRUD əməliyyatlarını tamamla",
                Priority = Priority.Yuksek,
                Status = Models.TaskStatus.DavamEdir,
                Assignee = "Anar M.",
                DueDate = DateTime.Today.AddDays(9),
                CreatedAt = DateTime.Today.AddDays(-3)
            },
            new TaskItem
            {
                Id = 2,
                Title = "UI dizayn yenilə",
                Description = "Dashboard komponentlərini Figma-ya uyğun yenilə",
                Priority = Priority.Orta,
                Status = Models.TaskStatus.Gozleyir,
                Assignee = "Leyla H.",
                DueDate = DateTime.Today.AddDays(15),
                CreatedAt = DateTime.Today.AddDays(-2)
            },
            new TaskItem
            {
                Id = 3,
                Title = "Unit testlər əlavə et",
                Description = "Bütün service funksiyaları üçün xUnit testləri yaz",
                Priority = Priority.Asagi,
                Status = Models.TaskStatus.Tamamlandi,
                Assignee = "Nicat R.",
                DueDate = DateTime.Today.AddDays(-2),
                CreatedAt = DateTime.Today.AddDays(-8)
            }
        );
    }
}
