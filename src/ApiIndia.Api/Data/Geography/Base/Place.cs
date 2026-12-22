namespace ApiIndia.Api.Data.Geography.Base;

/// <summary>A unit identified by its official LGD code.</summary>
public abstract class Place : SourcedRecord
{
    public required int Code { get; set; }
    public required string Name { get; set; }
    public string? LocalName { get; set; }
    public string[] Aliases { get; set; } = [];
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
}
