using System.ComponentModel.DataAnnotations;
namespace CampusMarket1.Models;

public class Favorite
{
    [Key]
    public int Id { get; set; }

    // Cheia straina catre anuntul adaugat la favorite
    [Required]
    public int ListingId { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    // Cheia straina catre utilizatorul caruia ii apartine lista de favorite
    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser User { get; set; } = null!;

}