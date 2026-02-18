using System.ComponentModel.DataAnnotations;

namespace Tickets.Models
{
    public class Flight
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string From { get; set; }

        [Required]
        [MaxLength(255)]
        public string To { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        // Връзка към поръчките за това събитие
        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
