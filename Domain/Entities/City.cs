
namespace Domain.Entities;

public partial class City
{   
    public Guid Id { get; set; }

    public string CityName { get; set; } = null!;

    public Guid StateId { get; set; }

    public virtual State State { get; set; } = default!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
