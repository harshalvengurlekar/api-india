using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Helplines;

/// <summary>A public helpline, either national or for one state.</summary>
public class Helpline : SourcedRecord
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string Number { get; set; }
    public required string CategoryCode { get; set; }
    public string? Description { get; set; }
    public required bool Is24x7 { get; set; }

    /// <summary>Indian Standard Time. Empty for 24x7 lines and when the hours are not known.</summary>
    public TimeOnly? OpensAt { get; set; }

    /// <summary>Earlier than OpensAt when the line closes the next morning.</summary>
    public TimeOnly? ClosesAt { get; set; }

    public required bool IsTollFree { get; set; }
    public required bool IsNational { get; set; }

    /// <summary>Empty for national rows.</summary>
    public int? StateCode { get; set; }
}
