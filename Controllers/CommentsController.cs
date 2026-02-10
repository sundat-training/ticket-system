using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TicketSystem.Hubs;
using TicketSystem.Models.DTOs;
using TicketSystem.Services;

namespace TicketSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IHubContext<TicketHub> _hubContext;

    public CommentsController(ITicketService ticketService, IHubContext<TicketHub> hubContext)
    {
        _ticketService = ticketService;
        _hubContext = hubContext;
    }

    [HttpGet("{ticketId}")]
    public async Task<ActionResult<List<CommentDto>>> GetComments(int ticketId)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(ticketId);
        if (ticket == null) return NotFound();
        return Ok(ticket.Comments.Select(CommentDto.FromComment));
    }

    [HttpPost]
    public async Task<ActionResult<CommentDto>> AddComment([FromBody] CreateCommentRequest request)
    {
        var comment = await _ticketService.AddCommentAsync(
            request.TicketId, 
            request.UserId, 
            request.Content, 
            request.IsInternal);

        if (comment == null) return NotFound();

        var dto = CommentDto.FromComment(comment);
        await _hubContext.Clients.Group($"ticket-{request.TicketId}").SendAsync("NewComment", dto);
        
        return CreatedAtAction(nameof(AddComment), new { ticketId = request.TicketId }, dto);
    }
}
