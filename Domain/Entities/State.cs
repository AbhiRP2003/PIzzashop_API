namespace Domain.Entities;

public partial class State
{
    public Guid Id { get; set; }

    public string StateName { get; set; } = null!;

    public Guid CountryId { get; set; }

    public virtual Country Country { get; set; } = default!;

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
