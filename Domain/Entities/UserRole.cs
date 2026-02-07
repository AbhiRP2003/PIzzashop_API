using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

[Table("user_roles")]
public partial class UserRole
{
    public Guid Id { get; set; }

    public string RoleName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // public virtual ICollection<RolePermission> RolePermissions { get; set; } = [];

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
