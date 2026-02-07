namespace Domain.BaseEntities;

public class SoftDeletableEntity<TKey> : BaseEntity<TKey>, ITrackableEntity
{
    public bool IsDeleted { get; set; } = false;
    public TKey DeletedBy { get; set; } = default!;
    public DateTime? DeletedAt { get; set; }
}
