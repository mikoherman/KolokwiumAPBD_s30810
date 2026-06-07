namespace Kolokwium.DTOs;

public class OrderInfoDto
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string User { get; set; }
    public List<PaymentDto> Payments { get; set; }
    public List<OrderItemDto> OrderItems { get; set; }
}

