using Ticket_Management_System.Models;

namespace Ticket_Management_System.Data
{
    public class DbSeeder
    {
        public static void SeedRoles(AppDbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = RoleName.MANAGER },
                    new Role { Name = RoleName.SUPPORT },
                    new Role { Name = RoleName.USER }
                );
                context.SaveChanges();
            }
        }
    }
}
