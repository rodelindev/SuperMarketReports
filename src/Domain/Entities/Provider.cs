using Domain.Common;

namespace Domain.Entities;

public class Provider : EntityBase<int>
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool Enabled { get; set; }
    public ICollection<Ingress> Ingresses { get; set; } = [];
}
