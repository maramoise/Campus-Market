using System.ComponentModel.DataAnnotations;
namespace CampusMarket1.Models;

public class SellerRequest
{
    [Key]
    public int RequestId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;
    public ApprovalStatus Status { get; set; } = ApprovalStatus.InAsteptare;
    public DateTime DataTrimitere { get; set; } = DateTime.UtcNow;
}