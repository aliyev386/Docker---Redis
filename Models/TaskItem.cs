using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tapşırıq adı mütləqdir")]
    [StringLength(100, ErrorMessage = "Ad 100 simvoldan çox ola bilməz")]
    [Display(Name = "Tapşırıq adı")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Təsvir")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Prioritet seçilməlidir")]
    [Display(Name = "Prioritet")]
    public Priority Priority { get; set; } = Priority.Orta;

    [Required(ErrorMessage = "Status seçilməlidir")]
    [Display(Name = "Status")]
    public TaskStatus Status { get; set; } = TaskStatus.Gozleyir;

    [Display(Name = "İcraçı")]
    [StringLength(50)]
    public string? Assignee { get; set; }

    [Display(Name = "Son tarix")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Yaradılma tarixi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum Priority
{
    [Display(Name = "Aşağı")]   Asagi = 0,
    [Display(Name = "Orta")]    Orta = 1,
    [Display(Name = "Yüksək")] Yuksek = 2
}

public enum TaskStatus
{
    [Display(Name = "Gözləyir")]    Gozleyir = 0,
    [Display(Name = "Davam edir")] DavamEdir = 1,
    [Display(Name = "Tamamlandı")] Tamamlandi = 2
}
