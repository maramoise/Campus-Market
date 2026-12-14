using System.ComponentModel.DataAnnotations;
namespace CampusMarket1.Models
{
    public enum ApprovalStatus
    {
        [Display(Name = "In asteptare")]
        InAsteptare,
        
        [Display(Name = "Aprobata")]
        Aprobata,
        
        [Display(Name = "Respinsa")]
        Respinsa
    }
    
}