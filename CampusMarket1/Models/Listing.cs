using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CampusMarket1.Models
{
    public class Listing
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Imaginea este obligatorie")]
        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prețul este obligatoriu")]
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Prețul trebuie să fie mai mare decât 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stocul nu poate fi negativ")]
        public int Stock { get; set; }

        [Required]
        public ProductCondition Condition { get; set; }

        // Cheia straina catre Category
        [Required]
        public int CategoryId { get; set; }

        [ValidateNever]
        public virtual Category Category { get; set; } = null!;

        // Cheia straina catre utilizatorul care vinde produsul
        [ValidateNever]
        public string SellerId { get; set; } = string.Empty;

        [ValidateNever]
        public virtual ApplicationUser Seller { get; set; } = null!;

        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.InAsteptare;

        public string? AdminFeedback { get; set; }
    }
}



