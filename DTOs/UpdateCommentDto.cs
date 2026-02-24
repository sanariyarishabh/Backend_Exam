using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.DTOs
{
    public class UpdateCommentDto
    {
        [Required]
        public string Comment { get; set; }
    }
}
