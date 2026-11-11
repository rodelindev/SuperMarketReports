using Domain.Common;

namespace Domain.Entities;

public class SaleDetail : EntityBase<int>
{
    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal SalePrice { get; set; }
    public decimal Discount { get; set; }
}