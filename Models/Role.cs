using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public RoleName Name { get; set; }

    }
}
