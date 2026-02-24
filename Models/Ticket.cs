using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;
using System.Text.Json.Serialization;
using Ticket_Management_System.Models;

namespace Ticket_Management_System.Models
{
    //public class Ticket
    //{
    //    [Key]
    //    public int Ticket_Id { get; set; }

    //    [Required]
    //    public string Title { get; set; }

    //    [Required]
    //    public string Description { get; set; }

    //    [Required]
    //    public TicketStatus Status { get; set; }

    //    [Required]
    //    public Tickets_Priority Priority { get; set; }



    //}

    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [MinLength(5)]
        public string Title { get; set; }

        [Required]
        [MinLength(10)]
        public string Description { get; set; }

        public TicketStatus Status { get; set; } = TicketStatus.OPEN;
        public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;

        // FK → Creator
        [ForeignKey(nameof(Creator))]
        public int CreatedBy { get; set; }

        public User Creator { get; set; }

        // FK → Assignee (nullable)
        [ForeignKey(nameof(Assignee))]
        public int? AssignedTo { get; set; }

        public User? Assignee { get; set; }   // must be nullable

        public DateTime Created_At { get; set; } = DateTime.UtcNow;
    }
}
