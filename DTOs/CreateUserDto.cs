using System.ComponentModel.DataAnnotations;

namespace Ticket_Management_System.DTOs
{
    public class CreateUserDTO
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required , MinLength(5)]
        public string Password { get; set; }

        [Required]  
        public int RoleId { get; set; }
    }
}
