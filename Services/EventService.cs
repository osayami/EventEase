using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<Event> events = new();

        public EventService()
        {
            InitializeMockData();
        }

        private void InitializeMockData()
        {
            events = new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Title = "Tech Conference 2026",
                    Description = "A comprehensive tech conference featuring keynotes from industry leaders, workshops, and networking sessions.",
                    EventDate = new DateTime(2026, 3, 15, 9, 0, 0),
                    Location = "San Francisco, CA",
                    Category = "Technology",
                    TicketPrice = 299.99m,
                    AvailableSeats = 500,
                    RegisteredAttendees = 342,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Tech+Conference",
                    Organizer = "Tech Events Inc."
                },
                new Event
                {
                    Id = 2,
                    Title = "Music Festival 2026",
                    Description = "Three-day music festival featuring pop, rock, and indie artists.",
                    EventDate = new DateTime(2026, 4, 20, 12, 0, 0),
                    Location = "Los Angeles, CA",
                    Category = "Music",
                    TicketPrice = 149.99m,
                    AvailableSeats = 1000,
                    RegisteredAttendees = 768,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Music+Festival",
                    Organizer = "Live Music Productions"
                },
                new Event
                {
                    Id = 3,
                    Title = "Business Networking Lunch",
                    Description = "An exclusive networking lunch for entrepreneurs and business professionals.",
                    EventDate = new DateTime(2026, 2, 14, 12, 30, 0),
                    Location = "New York, NY",
                    Category = "Business",
                    TicketPrice = 79.99m,
                    AvailableSeats = 100,
                    RegisteredAttendees = 87,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Networking+Lunch",
                    Organizer = "Business Network Group"
                },
                new Event
                {
                    Id = 4,
                    Title = "Art Exhibition Opening",
                    Description = "Contemporary art exhibition showcasing works from emerging artists.",
                    EventDate = new DateTime(2026, 3, 1, 18, 0, 0),
                    Location = "Chicago, IL",
                    Category = "Art",
                    TicketPrice = 25.00m,
                    AvailableSeats = 200,
                    RegisteredAttendees = 145,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Art+Exhibition",
                    Organizer = "Modern Art Collective"
                },
                new Event
                {
                    Id = 5,
                    Title = "Web Development Workshop",
                    Description = "Hands-on workshop covering the latest web development frameworks and technologies.",
                    EventDate = new DateTime(2026, 3, 10, 10, 0, 0),
                    Location = "Austin, TX",
                    Category = "Technology",
                    TicketPrice = 199.99m,
                    AvailableSeats = 50,
                    RegisteredAttendees = 48,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Web+Workshop",
                    Organizer = "Code Academy"
                }
            };
        }

        public Task<List<Event>> GetAllEventsAsync()
        {
            return Task.FromResult(events);
        }

        public Task<Event> GetEventByIdAsync(int id)
        {
            var @event = events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(@event);
        }

        public Task<List<Event>> GetEventsByCategoryAsync(string category)
        {
            var filteredEvents = events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult(filteredEvents);
        }

        public Task<bool> RegisterForEventAsync(int eventId, string attendeeName)
        {
            var @event = events.FirstOrDefault(e => e.Id == eventId);
            if (@event != null && @event.AvailableSeats > @event.RegisteredAttendees)
            {
                @event.RegisteredAttendees++;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
