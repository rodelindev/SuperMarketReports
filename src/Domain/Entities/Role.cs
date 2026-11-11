using Domain.Common;

namespace Domain.Entities;

public class Role : EntityBase<int>
{
    public string Name { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public ICollection<UserData> Users { get; set; } = [];
}