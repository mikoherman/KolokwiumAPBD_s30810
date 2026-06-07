namespace Kolokwium.DTOs;

public class OrderItemDto
{
    public ProductDto Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

