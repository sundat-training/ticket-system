using TicketSystem.Models.Entities;

namespace TicketSystem.Models.DTOs;

public class CommentDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }

    public static CommentDto FromComment(Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            UserId = comment.UserId,
            UserName = comment.User?.FullName ?? "Unknown",
            Content = comment.Content,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt
        };
    }
}

public class CreateCommentRequest
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
}

public class UpdateStatusRequest
{
    public TicketStatus Status { get; set; }
}
