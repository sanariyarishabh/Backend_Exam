using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Ticket_Management_System.Data;
using Ticket_Management_System.DTOs;
using Ticket_Management_System.Models;

[ApiController]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CommentsController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost("tickets/{ticketId}/comments")]
    public async Task<IActionResult> Add(int ticketId, CreateCommentDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var role = User.FindFirst(ClaimTypes.Role)!.Value;

        var ticket = await _context.Tickets.FindAsync(ticketId);
        if (ticket == null) return NotFound();

        if (role == "USER" && ticket.CreatedBy != userId)
            return Forbid();

        if (role == "SUPPORT" && ticket.AssignedTo != userId)
            return Forbid();

        var comment = new TicketComment
        {
            TicketId = ticketId,
            UserId = userId,
            Comment = dto.Comment
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }

    [Authorize]
    [HttpGet("tickets/{ticketId}/comments")]
    public async Task<IActionResult> Get(int ticketId)
    {
        var comments = await _context.TicketComments
            .Include(c => c.User)
            .Where(c => c.TicketId == ticketId)
            .ToListAsync();

        return Ok(comments);
    }

    [Authorize]
    [HttpPatch("comments/{id}")]
    public async Task<IActionResult> Update(int id, UpdateCommentDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var role = User.FindFirst(ClaimTypes.Role)!.Value;

        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null) return NotFound();

        if (comment.UserId != userId && role != "MANAGER")
            return Forbid();

        comment.Comment = dto.Comment;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize]
    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var role = User.FindFirst(ClaimTypes.Role)!.Value;

        var comment = await _context.TicketComments.FindAsync(id);
        if (comment == null) return NotFound();

        if (comment.UserId != userId && role != "MANAGER")
            return Forbid();

        _context.TicketComments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}