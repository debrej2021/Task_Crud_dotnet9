namespace TaskTracker.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;
    public Enums.Priority Priority { get; set; } = Enums.Priority.Medium;
    public DateTime DueDate { get; set; } // Mandatory field
    public Guid UserId { get; set; }
    
    // Navigation property
    public User User { get; set; } = null!;
}

