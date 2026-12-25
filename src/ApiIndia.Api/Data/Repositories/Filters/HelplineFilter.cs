namespace ApiIndia.Api.Data.Repositories.Filters;

/// <summary>What to narrow helplines down by. A filter left empty is not applied.</summary>
public sealed record HelplineFilter
{
    public bool NationalOnly { get; init; }
    public string? Name { get; init; }

    /// <summary>Keeps national helplines and this state's.</summary>
    public int? StateCode { get; init; }

    public string? CategoryCode { get; init; }
    public bool? Is24x7 { get; init; }
    public TimeOnly? OpenFrom { get; init; }
    public TimeOnly? OpenTill { get; init; }
}
