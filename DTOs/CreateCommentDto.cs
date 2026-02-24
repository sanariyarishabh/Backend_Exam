using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.DTOs
{
    public class CreateCommentDto
    {
        [Required]
        public string Comment { get; set; }
    }
}
