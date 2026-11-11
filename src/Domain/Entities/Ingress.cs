using Domain.Common;

namespace Domain.Entities;

public class Ingress : EntityBase<int>
{
    public int ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;
    public int UserDataId { get; set; }
    public UserData UserData { get; set; } = null!;
    public DateTime DateTime { get; set; }
    public decimal Total { get; set; }
    public decimal Tax { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public ICollection<IngressDetail> IngressDetails { get; set; } = [];
}