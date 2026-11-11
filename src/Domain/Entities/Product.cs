using Domain.Common;

namespace Domain.Entities;

public class Product : EntityBase<int>
{
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public bool Enabled { get; set; }
    public ICollection<SaleDetail> SaleDetails { get; set; } = [];
    public ICollection<IngressDetail> IngressDetails { get; set; } = [];
}