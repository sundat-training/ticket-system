namespace TicketSystem.Models.Entities;

public class Ticket
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public Severity Severity { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    
    public int CreatedByUserId { get; set; }
    public User CreatedBy { get; set; } = null!;
    
    public int? AssignedToUserId { get; set; }
    public User? AssignedTo { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
    
    public List<Comment> Comments { get; set; } = new();
    public List<Attachment> Attachments { get; set; } = new();
}

public enum TicketCategory
{
    Hardware,
    Software,
    Network,
    Access,
    Other
}

public enum Severity
{
    Low,
    Medium,
    High,
    Critical
}

public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TicketStatus
{
    Open,
    InProgress,
    WaitingOnUser,
    Resolved,
    Closed
}
