using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.Models
{
    public class TicketComment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }

        public Ticket Ticket { get; set; }

        [Required]
        public int UserId { get; set; }

        public User User { get; set; }

        [Required]
        public string Comment { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;
    }
}
