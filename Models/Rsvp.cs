namespace Ventify.Models
{
    /// <summary>
    /// Represents an attendee's reservation for a specific community event.
    /// </summary>
    public class Rsvp
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}