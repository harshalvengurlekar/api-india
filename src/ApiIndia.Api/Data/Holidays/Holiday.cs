using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Holidays;

/// <summary>A holiday on the central government's list or on one state's list.</summary>
public class Holiday : SourcedRecord
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? HindiName { get; set; }

    /// <summary>The name in the state's own language, such as Marathi.</summary>
    public string? LocalName { get; set; }

    public required DateOnly Date { get; set; }
    public required string HolidayType { get; set; }
    public required bool IsNational { get; set; }

    /// <summary>Empty for national rows.</summary>
    public int? StateCode { get; set; }
}
