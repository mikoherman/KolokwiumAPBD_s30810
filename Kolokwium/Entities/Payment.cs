using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium.Entities;

[Table("Payments")]
public class Payment
{
    [Key]
    public int PaymentId { get; set; }
    [MaxLength(100)]
    public string PaymentMethod { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }
    [MaxLength(100)]
    public string PaymentStatus { get; set; } = string.Empty;
    public int OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;
}
