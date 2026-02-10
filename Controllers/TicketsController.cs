using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TicketSystem.Hubs;
using TicketSystem.Models.DTOs;
using TicketSystem.Models.Entities;
using TicketSystem.Services;

namespace TicketSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IHubContext<TicketHub> _hubContext;

    public TicketsController(ITicketService ticketService, IHubContext<TicketHub> hubContext)
    {
        _ticketService = ticketService;
        _hubContext = hubContext;
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> GetAllTickets()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        return Ok(tickets.Select(TicketDto.FromTicket));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicket(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound();
        return Ok(TicketDto.FromTicket(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket([FromBody] CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Severity = request.Severity,
            CreatedByUserId = request.CreatedByUserId
        };

        var created = await _ticketService.CreateTicketAsync(ticket);
        var dto = TicketDto.FromTicket(created);
        
        Console.WriteLine($"[SignalR] Sende NewTicket an alle Clients: {dto.TicketNumber}");
        await _hubContext.Clients.All.SendAsync("NewTicket", dto);
        Console.WriteLine($"[SignalR] NewTicket gesendet für Ticket {dto.TicketNumber}");
        
        return CreatedAtAction(nameof(GetTicket), new { id = created.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TicketDto>> UpdateTicket(int id, [FromBody] Ticket ticket)
    {
        var updated = await _ticketService.UpdateTicketAsync(id, ticket);
        if (updated == null) return NotFound();
        
        var dto = TicketDto.FromTicket(updated);
        Console.WriteLine($"[SignalR] Sende TicketUpdated für Ticket {dto.TicketNumber}");
        await _hubContext.Clients.All.SendAsync("TicketUpdated", dto);
        Console.WriteLine($"[SignalR] TicketUpdated gesendet für Ticket {dto.TicketNumber}");
        
        return Ok(dto);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<TicketDto>> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var success = await _ticketService.UpdateTicketStatusAsync(id, request.Status);
        if (!success) return NotFound();

        var ticket = await _ticketService.GetTicketByIdAsync(id);
        var dto = TicketDto.FromTicket(ticket!);
        
        Console.WriteLine($"[SignalR] Sende StatusChanged für Ticket {id}: {request.Status}");
        await _hubContext.Clients.All.SendAsync("StatusChanged", new { TicketId = id, Status = request.Status });
        await _hubContext.Clients.Group($"ticket-{id}").SendAsync("TicketUpdated", dto);
        Console.WriteLine($"[SignalR] StatusChanged gesendet für Ticket {id}");
        
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var success = await _ticketService.DeleteTicketAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
