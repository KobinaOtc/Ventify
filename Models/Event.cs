using System.ComponentModel.DataAnnotations;

namespace Ventify.Models
{
    /// <summary>
    /// Represents a community event created by an organizer.
    /// </summary>
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date and time are required.")]
        public DateTime EventDate { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; } = string.Empty;

        [Range(1, 5000, ErrorMessage = "Capacity must be between 1 and 5,000 attendees.")]
        public int Capacity { get; set; } = 50;

        [Url(ErrorMessage = "Please enter a valid image URL.")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// The Identity User ID of the organizer who created this event.
        /// </summary>
        public string OrganizerId { get; set; } = string.Empty;

        /// <summary>
        /// Display email or username of the organizer.
        /// </summary>
        public string OrganizerName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Navigation property for all RSVPs associated with this event.
        /// </summary>
        public ICollection<Rsvp> Rsvps { get; set; } = new List<Rsvp>();
    }
}