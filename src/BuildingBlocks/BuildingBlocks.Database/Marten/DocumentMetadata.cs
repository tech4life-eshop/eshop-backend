namespace BuildingBlocks.Database.Marten;

public abstract class DocumentMetadata : ITracked, IVersioned, ISoftDeleted
{
    public string CorrelationId { get; set; } = null!;

    public string CausationId { get; set; } = null!;

    public string LastModifiedBy { get; set; } = null!;

    public Guid Version { get; set; }

    public bool Deleted { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public DateTimeOffset LastModified { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}