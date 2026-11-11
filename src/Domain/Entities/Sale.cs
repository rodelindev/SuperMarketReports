using Domain.Common;

namespace Domain.Entities;

public class Sale : EntityBase<int>
{
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int UserId { get; set; }
    public UserData UserData { get; set; } = null!;
    public DateTime DateTime { get; set; }
    public decimal Total { get; set; }
    public decimal Tax { get; set; }
    public bool Enabled { get; set; }
    public ICollection<SaleDetail> SaleDetails { get; set; } = [];
}