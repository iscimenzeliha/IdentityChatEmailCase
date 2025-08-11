using IdentityChatEmailApp.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace IdentityChatEmailApp.Context
{
    public class EmailContext:IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-Q6KQKGH;Initial Catalog=EmailChatAppDb;Integrated Security=True;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Message> Messages { get; set; }

    }
}
