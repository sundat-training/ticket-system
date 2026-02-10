using Microsoft.AspNetCore.SignalR;
using TicketSystem.Models.DTOs;

namespace TicketSystem.Hubs;

public class TicketHub : Hub
{
    public async Task SubscribeToTicket(int ticketId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    public async Task UnsubscribeFromTicket(int ticketId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    public async Task NotifyNewTicket(TicketDto ticket)
    {
        await Clients.All.SendAsync("NewTicket", ticket);
    }

    public async Task NotifyTicketUpdated(TicketDto ticket)
    {
        await Clients.Group($"ticket-{ticket.Id}").SendAsync("TicketUpdated", ticket);
    }

    public async Task NotifyNewComment(int ticketId, CommentDto comment)
    {
        await Clients.Group($"ticket-{ticketId}").SendAsync("NewComment", comment);
    }

    public async Task NotifyStatusChanged(int ticketId, string status)
    {
        await Clients.Group($"ticket-{ticketId}").SendAsync("StatusChanged", new { TicketId = ticketId, Status = status });
    }
}
