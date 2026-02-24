using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_Management_System.Data;
using Ticket_Management_System.Models;
using Ticket_Management_System.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Ticket_Management_System.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {

        private readonly AppDbContext _context;

        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "USER,MANAGER")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateTicketDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                CreatedBy = userId
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return StatusCode(201, "Ticket Created Successfully...");
        }

        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.Creator)
                .Include(t => t.Assignee);

            if (role == "USER")
            {
                query = query.Where(t => t.CreatedBy == userId);
            }

            if (role == "MANAGER")
            {
                query = query.Where(t => t.AssignedTo == userId);
            }

            return Ok(await query.ToListAsync());
        }

        [Authorize(Roles = "SUPPORT,MANAGER")]
        [HttpPatch("{id}/assign")]
        public async Task<IActionResult> Assign(int id, AssignTicketDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound("Ticket not found");
            var user = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == dto.UserId);

            if (user == null || user.Role.Name == RoleName.USER)
                return BadRequest("Cannot assign to USER role.");

            ticket.AssignedTo = dto.UserId;
            ticket.Status = TicketStatus.IN_PROGRESS;

            await _context.SaveChangesAsync();
            return NoContent();

        }

        //[Authorize(Roles = "MANAGER,SUPPORT")]
        //[HttpPatch("{id}/status")]
        //public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDto dto)
        //{
        //    var ticket = await _context.Tickets.FindAsync(id);
        //    if (ticket == null) return NotFound();

        //    bool valid = (ticket.Status, dto.Status) switch
        //    {
        //        (TicketStatus.OPEN, TicketStatus.IN_PROGRESS) => true,
        //        (TicketStatus.IN_PROGRESS, TicketStatus.RESOLVED) => true,
        //        (TicketStatus.RESOLVED, TicketStatus.CLOSED) => true,
        //        _ => false
        //    };

        //    if (!valid)
        //        return BadRequest("Invalid status transition.");

        //    ticket.Status = dto.Status;
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        [Authorize(Roles = "MANAGER,SUPPORT")]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            bool valid = (ticket.Status, dto.Status) switch
            {
                (TicketStatus.OPEN, TicketStatus.IN_PROGRESS) => true,
                (TicketStatus.IN_PROGRESS, TicketStatus.RESOLVED) => true,
                (TicketStatus.RESOLVED, TicketStatus.CLOSED) => true,
                _ => false
            };

            if (!valid)
                return BadRequest("Invalid status transition.");

            var log = new TicketStatusLog
            {
                TicketId = ticket.Id,
                OldStatus = ticket.Status,
                NewStatus = dto.Status,
                ChangedBy = userId
            };

            _context.TicketStatusLogs.Add(log);

            ticket.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = "MANAGER")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound("Ticket not found.");

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
