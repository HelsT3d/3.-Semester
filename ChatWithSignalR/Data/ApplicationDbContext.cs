using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ChatWithSignalR.Models;

namespace ChatWithSignalR.Data
{ 
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
       //public DbSet<Message> Messages { get; set; }

       // protected override void OnModelCreating(ModelBuilder builder)
       // {
       //     base.OnModelCreating(builder);

       //     builder.Entity<ApplicationUser>()
       //        .HasMany(a => a.Messages)
       //        .WithOne(m => m.ApplicationUser)
       //        .HasForeignKey(m => m.ApplicationUserId)
       //        .IsRequired();
       // }


    }
}
