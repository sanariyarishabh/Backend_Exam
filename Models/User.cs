using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Ticket_Management_System.Models
{
    //public class User
    //{
    //    [Key]
    //    public int UserId { get; set; }

    //    [Required]
    //    public string Name { get; set; }

    //    [Required]
    //    public string Email { get; set; }

    //    [Required]
    //    public string Password { get; set; }

    //    public DateTime CreatedAt { get; set; }

    //    [ForeignKey("RoleId")]
    //    public int RoleId { get; set; }

    //    [JsonIgnore]
    //    public Role? Roles { get; set; }

    //    [JsonIgnore]
    //    public ICollection<Role>? Role { get; set; } = new List<Role>();
    //}

    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } 

        public int RoleId { get; set; }
        public Role Role { get; set; }

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        
    }
}
