namespace EventEase.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public decimal TicketPrice { get; set; }
        public int AvailableSeats { get; set; }
        public int RegisteredAttendees { get; set; }
        public string ImageUrl { get; set; }
        public string Organizer { get; set; }
    }
}
