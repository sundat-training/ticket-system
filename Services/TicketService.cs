using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models.Entities;

namespace TicketSystem.Services;

public interface ITicketService
{
    Task<List<Ticket>> GetAllTicketsAsync();
    Task<List<Ticket>> GetTicketsByUserAsync(int userId);
    Task<Ticket?> GetTicketByIdAsync(int id);
    Task<Ticket> CreateTicketAsync(Ticket ticket);
    Task<Ticket?> UpdateTicketAsync(int id, Ticket ticket);
    Task<bool> UpdateTicketStatusAsync(int id, TicketStatus status);
    Task<Comment?> AddCommentAsync(int ticketId, int userId, string content, bool isInternal = false);
    Task<bool> DeleteTicketAsync(int id);
    Task<string> GenerateTicketNumberAsync();
}

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;
    private readonly IPriorityCalculator _priorityCalculator;

    public TicketService(ApplicationDbContext context, IPriorityCalculator priorityCalculator)
    {
        _context = context;
        _priorityCalculator = priorityCalculator;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _context.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Ticket>> GetTicketsByUserAsync(int userId)
    {
        return await _context.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
            .Where(t => t.CreatedByUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        ticket.TicketNumber = await GenerateTicketNumberAsync();
        ticket.Priority = _priorityCalculator.CalculatePriority(ticket.Category, ticket.Severity);
        ticket.Status = TicketStatus.Open;
        ticket.CreatedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        
        return await GetTicketByIdAsync(ticket.Id) ?? ticket;
    }

    public async Task<Ticket?> UpdateTicketAsync(int id, Ticket ticket)
    {
        var existing = await _context.Tickets.FindAsync(id);
        if (existing == null) return null;

        existing.Title = ticket.Title;
        existing.Description = ticket.Description;
        existing.Category = ticket.Category;
        existing.Severity = ticket.Severity;
        existing.Priority = _priorityCalculator.CalculatePriority(ticket.Category, ticket.Severity);
        existing.AssignedToUserId = ticket.AssignedToUserId;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetTicketByIdAsync(id);
    }

    public async Task<bool> UpdateTicketStatusAsync(int id, TicketStatus status)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return false;

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        
        if (status == TicketStatus.Resolved)
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Comment?> AddCommentAsync(int ticketId, int userId, string content, bool isInternal = false)
    {
        var ticket = await _context.Tickets.FindAsync(ticketId);
        if (ticket == null) return null;

        var comment = new Comment
        {
            TicketId = ticketId,
            UserId = userId,
            Content = content,
            IsInternal = isInternal,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await _context.Comments
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == comment.Id);
    }

    public async Task<bool> DeleteTicketAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return false;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string> GenerateTicketNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Tickets
            .Where(t => t.CreatedAt.Year == year)
            .CountAsync();
        
        return $"TICK-{year}-{count + 1:D4}";
    }
}
