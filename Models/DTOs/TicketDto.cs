using TicketSystem.Models.Entities;

namespace TicketSystem.Models.DTOs;

public class TicketDto
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string Status { get; set; } = string.Empty;
    
    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    
    public int? AssignedToUserId { get; set; }
    public string? AssignedToName { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    
    public List<CommentDto> Comments { get; set; } = new();

    public static TicketDto FromTicket(Ticket ticket)
    {
        return new TicketDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.ToString(),
            Severity = ticket.Severity.ToString(),
            Priority = (int)ticket.Priority,
            Status = ticket.Status.ToString(),
            CreatedByUserId = ticket.CreatedByUserId,
            CreatedByName = ticket.CreatedBy?.FullName ?? "Unknown",
            AssignedToUserId = ticket.AssignedToUserId,
            AssignedToName = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            ResolvedAt = ticket.ResolvedAt,
            Comments = ticket.Comments?.Select(CommentDto.FromComment).ToList() ?? new List<CommentDto>()
        };
    }
}

public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public Severity Severity { get; set; }
    public int CreatedByUserId { get; set; }
}
