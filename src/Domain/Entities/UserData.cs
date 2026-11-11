using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities;

[Table(nameof(UserData))]
public class UserData : EntityBase<int>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public ICollection<Sale> Sales { get; set; } = [];
    public ICollection<Ingress> Ingresses { get; set; } = [];
}