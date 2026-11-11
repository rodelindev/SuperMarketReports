namespace Domain.Entities;

public class IngressDetail
{
    public int IngressId { get; set; }
    public Ingress Ingress { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Cost { get; set; }
}