using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium.Entities;

[Table("Orders")]
public class Order
{
    [Key]
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    [MaxLength(100)]
    public string Status { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = [];
}
