using Microsoft.EntityFrameworkCore;
using Ventify.Models;

namespace Ventify.Data
{
    /// <summary>
    /// Applies pending EF Core migrations and seeds initial sample community events on startup.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Automatically apply any pending migrations (ideal for cloud deployments)
            await db.Database.MigrateAsync();

            if (await db.Events.AnyAsync())
                return;

            var sampleEvents = new List<Event>
            {
                new()
                {
                    Title = "Saturday Neighborhood Park Cleanup",
                    Description = "Join neighbors for a morning cleanup at Central Park! Gloves, trash bags, and refreshments will be provided. Great for families and volunteers of all ages.",
                    EventDate = DateTime.Now.AddDays(5).Date.AddHours(9),
                    Location = "Central Park North Pavilion",
                    Capacity = 40,
                    OrganizerId = "seed-organizer",
                    OrganizerName = "Community Outreach Team",
                    ImageUrl = "https://images.unsplash.com/photo-1559027615-cd4628902d4a?auto=format&fit=crop&w=900&q=80"
                },
                new()
                {
                    Title = "Local Developers & Tech Meetup",
                    Description = "An informal evening of lightning talks, networking, and Q&A covering .NET Blazor, web accessibility, and career growth in software development.",
                    EventDate = DateTime.Now.AddDays(10).Date.AddHours(18).AddMinutes(30),
                    Location = "Innovation Hub — Room 204",
                    Capacity = 25,
                    OrganizerId = "seed-organizer",
                    OrganizerName = "Accra & Global Tech Circle",
                    ImageUrl = "https://images.unsplash.com/photo-1515187029135-18ee286d815b?auto=format&fit=crop&w=900&q=80"
                },
                new()
                {
                    Title = "Weekend Community Farmers & Makers Market",
                    Description = "Support local growers, bakers, and artisans. Live acoustic music, fresh produce, and handmade crafts right in the town square.",
                    EventDate = DateTime.Now.AddDays(14).Date.AddHours(10),
                    Location = "Town Square Courtyard",
                    Capacity = 150,
                    OrganizerId = "seed-organizer",
                    OrganizerName = "Civic Events Committee",
                    ImageUrl = "https://images.unsplash.com/photo-1488459716781-31db52582fe9?auto=format&fit=crop&w=900&q=80"
                }
            };

            db.Events.AddRange(sampleEvents);
            await db.SaveChangesAsync();
        }
    }
}