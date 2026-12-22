namespace ApiIndia.Api.Data.Geography.Base;

/// <summary>Provenance and review state carried by every record.</summary>
public abstract class SourcedRecord
{
    public required string SourceUrl { get; set; }
    public required DateTimeOffset FetchedAt { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }
    public string Status { get; set; } = RecordStatus.Pending;
}
