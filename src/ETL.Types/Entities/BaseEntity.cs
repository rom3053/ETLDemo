namespace ETL.Types.Entities;

public class BaseEntity
{
    public Guid Id { get; } = Guid.NewGuid();
}
