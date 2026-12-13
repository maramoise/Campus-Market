using System.ComponentModel.DataAnnotations;

namespace CampusMarket1.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        // Cheia straina catre anuntul evaluat
        [Required]
        public int ProductId { get; set; }

        public virtual Listing Product { get; set; } = null!;

        // Utilizatorul care scrie review-ul
        public string? UserId { get; set; }

        public virtual ApplicationUser? User { get; set; }

        [Range(1, 5, ErrorMessage = "Nota trebuie sa fie intre 1 si 5")]
        public int? Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
