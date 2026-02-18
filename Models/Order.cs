namespace Tickets.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderedOn { get; set; }


        public int TicketsCount { get; set; }

        // Връзка към Flight
        public int FlightId { get; set; }
        public Flight Flight { get; set; }

        // Връзка към Customer (User)
        public string CustomerId { get; set; }
        public ApplicationUser Customer { get; set; }
    }
}
