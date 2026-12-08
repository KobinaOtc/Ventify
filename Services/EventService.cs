using Microsoft.EntityFrameworkCore;
using Ventify.Data;
using Ventify.Models;

namespace Ventify.Services
{
    /// <summary>
    /// Handles all business logic, CRUD operations, and RSVP capacity validation for Ventify events.
    /// </summary>
    public class EventService(IServiceScopeFactory scopeFactory)
    {
        /// <summary>
        /// Retrieves all events ordered by upcoming date, including their RSVPs.
        /// </summary>
        public async Task<List<Event>> GetAllEventsAsync()
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await db.Events
                .Include(e => e.Rsvps)
                .OrderBy(e => e.EventDate)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a single event by ID, including its attendee RSVP list.
        /// </summary>
        public async Task<Event?> GetEventByIdAsync(int id)
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await db.Events
                .Include(e => e.Rsvps)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        /// <summary>
        /// Creates a new event in the database.
        /// </summary>
        public async Task<(bool Success, string Message)> CreateEventAsync(Event newEvent)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                newEvent.CreatedAt = DateTime.UtcNow;
                db.Events.Add(newEvent);
                await db.SaveChangesAsync();

                return (true, "Event created successfully!");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to create event: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing event if the requesting user is the organizer.
        /// </summary>
        public async Task<(bool Success, string Message)> UpdateEventAsync(Event updatedEvent, string userId)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var existing = await db.Events.FindAsync(updatedEvent.Id);
                if (existing is null)
                    return (false, "Event not found.");

                if (existing.OrganizerId != userId)
                    return (false, "You are not authorized to edit this event.");

                existing.Title = updatedEvent.Title;
                existing.Description = updatedEvent.Description;
                existing.EventDate = updatedEvent.EventDate;
                existing.Location = updatedEvent.Location;
                existing.Capacity = updatedEvent.Capacity;
                existing.ImageUrl = updatedEvent.ImageUrl;

                await db.SaveChangesAsync();
                return (true, "Event updated successfully!");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to update event: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes an event if the requesting user is the organizer.
        /// </summary>
        public async Task<(bool Success, string Message)> DeleteEventAsync(int eventId, string userId)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var existing = await db.Events.FindAsync(eventId);
                if (existing is null)
                    return (false, "Event not found.");

                if (existing.OrganizerId != userId)
                    return (false, "You are not authorized to delete this event.");

                db.Events.Remove(existing);
                await db.SaveChangesAsync();

                return (true, "Event deleted successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to delete event: {ex.Message}");
            }
        }

        /// <summary>
        /// Toggles a user's RSVP for an event, enforcing maximum capacity limits.
        /// </summary>
        public async Task<(bool Success, string Message)> ToggleRsvpAsync(int eventId, string userId, string userEmail)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var ev = await db.Events
                    .Include(e => e.Rsvps)
                    .FirstOrDefaultAsync(e => e.Id == eventId);

                if (ev is null)
                    return (false, "Event not found.");

                var existingRsvp = ev.Rsvps.FirstOrDefault(r => r.UserId == userId);

                if (existingRsvp is not null)
                {
                    db.Rsvps.Remove(existingRsvp);
                    await db.SaveChangesAsync();
                    return (true, "Your RSVP has been canceled.");
                }

                if (ev.Rsvps.Count >= ev.Capacity)
                    return (false, "Sorry, this event has reached maximum capacity.");

                var newRsvp = new Rsvp
                {
                    EventId = eventId,
                    UserId = userId,
                    UserEmail = userEmail,
                    CreatedAt = DateTime.UtcNow
                };

                db.Rsvps.Add(newRsvp);
                await db.SaveChangesAsync();
                return (true, "RSVP confirmed! You're on the list.");
            }
            catch (Exception ex)
            {
                return (false, $"Could not process RSVP: {ex.Message}");
            }
        }
    }
}