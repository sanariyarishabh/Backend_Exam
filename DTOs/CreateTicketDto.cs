using System.ComponentModel.DataAnnotations;
using Ticket_Management_System.Models;

namespace Ticket_Management_System.DTOs
{
    public class CreateTicketDto
    {
        [Required, MinLength(5)]
        public string Title { get; set; }

        [Required, MinLength(10)]
        public string Description { get; set; }

        public TicketPriority Priority { get; set; }
    }
}
