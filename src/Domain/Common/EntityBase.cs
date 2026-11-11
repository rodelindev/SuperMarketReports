using System.ComponentModel.DataAnnotations;

namespace Domain.Common;

public abstract class EntityBase<TKey>
{
    [Key]
    public required TKey Id { get; set; }
}