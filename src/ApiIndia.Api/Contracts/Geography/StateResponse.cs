using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Contracts.Geography;

public sealed record StateResponse
{
    public required int Code { get; set; }
    public required string Name { get; set; }
    public required string? LocalName { get; set; }
    public required ValueList<string> Aliases { get; set; }
    public required bool IsUnionTerritory { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static StateResponse FromState(State state)
    {
        return new()
        {
            Code = state.Code,
            Name = state.Name,
            LocalName = state.LocalName,
            Aliases = [.. state.Aliases],
            IsUnionTerritory = state.IsUnionTerritory,
            SourceUrl = state.SourceUrl,
            LastVerifiedAt = state.LastVerifiedAt
        };
    }
}
