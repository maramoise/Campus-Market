using System.ComponentModel.DataAnnotations;

namespace CampusMarket1.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        // Cheia straina catre anuntul adaugat in cos
        [Required]
        public int ListingId { get; set; }

        public virtual Listing Listing { get; set; } = null!;

        // Cheia straina catre utilizatorul caruia ii apartine cosul
        [Required]
        public string UserId { get; set; } = string.Empty;

        public virtual ApplicationUser User { get; set; } = null!;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie sa fie cel putin 1")]
        public int Quantity { get; set; }
    }
}