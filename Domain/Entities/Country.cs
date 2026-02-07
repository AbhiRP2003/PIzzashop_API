namespace Domain.Entities;

public partial class Country
{
    public Guid Id { get; set; }

    public string CountryName { get; set; } = null!;

    public virtual ICollection<State> States { get; set; } = new List<State>();
    
    public virtual ICollection<User> Users { get; set; } = new List<User>();

}
