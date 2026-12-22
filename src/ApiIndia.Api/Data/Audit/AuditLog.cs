namespace ApiIndia.Api.Data.Audit;

/// <summary>One change to one row. Old and new values are stored as JSON.</summary>
public class AuditLog
{
    public long Id { get; set; }
    public required string SchemaName { get; set; }
    public required string TableName { get; set; }
    public required string Operation { get; set; }
    public string? OldData { get; set; }
    public string? NewData { get; set; }

    /// <summary>Defaults to the database user when not set.</summary>
    public string ChangedBy { get; set; } = null!;

    /// <summary>Defaults to the time of the insert when not set.</summary>
    public DateTimeOffset ChangedAt { get; set; }
}
