using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ventify.Models;

namespace Ventify.Data
{
    /// <summary>
    /// Primary Entity Framework Core database context for Ventify.
    /// Extends IdentityDbContext to support ASP.NET Core Identity authentication.
    /// </summary>
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Rsvp> Rsvps => Set<Rsvp>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Prevent duplicate RSVPs by the same user for the same event
            builder.Entity<Rsvp>()
                .HasIndex(r => new { r.EventId, r.UserId })
                .IsUnique();

            // Cascade delete RSVPs when an event is deleted
            builder.Entity<Rsvp>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Rsvps)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}