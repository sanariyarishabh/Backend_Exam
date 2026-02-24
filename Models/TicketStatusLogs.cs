using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.Models
{
    public class TicketStatusLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }

        public Ticket Ticket { get; set; }

        [Required]
        public TicketStatus OldStatus { get; set; }

        [Required]
        public TicketStatus NewStatus { get; set; }

        [Required]
        public int ChangedBy { get; set; }

        public User ChangedByUser { get; set; }

        public DateTime Changed_At { get; set; } = DateTime.UtcNow;
    }
}
