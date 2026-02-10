namespace TicketSystem.Models.Entities;

public class Attachment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    
    public int UploadedByUserId { get; set; }
    public User UploadedBy { get; set; } = null!;
    
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
