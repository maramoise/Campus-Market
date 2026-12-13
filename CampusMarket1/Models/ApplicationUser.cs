using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CampusMarket1.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Numele afisat este obligatoriu")]
        public string DisplayName { get; set; } = string.Empty;

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}