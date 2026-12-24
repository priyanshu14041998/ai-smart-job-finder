namespace JobFinder.Domain.Entities;

/// <summary>Entities whose timestamps are maintained by the DbContext on save.</summary>
public interface IAuditable
{
    DateTime CreatedAtUtc { get; set; }
    DateTime? UpdatedAtUtc { get; set; }
}

public abstract class BaseEntity : IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
