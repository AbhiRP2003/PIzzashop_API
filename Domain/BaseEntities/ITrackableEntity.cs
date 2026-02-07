namespace Domain.BaseEntities;

public interface ITrackableEntity
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}
