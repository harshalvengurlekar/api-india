using ApiIndia.Api.Data.Helplines;

namespace ApiIndia.Api.Contracts.Helplines;

public sealed record HelplineResponse
{
    public required long Id { get; set; }
    public required string Name { get; set; }
    public required string Number { get; set; }
    public required string CategoryCode { get; set; }
    public required string? Description { get; set; }
    public required bool Is24x7 { get; set; }

    /// <summary>Indian Standard Time. Empty for 24x7 lines and when the hours are not known.</summary>
    public required TimeOnly? OpensAt { get; set; }

    /// <summary>Earlier than OpensAt when the line closes the next morning.</summary>
    public required TimeOnly? ClosesAt { get; set; }

    public required bool IsTollFree { get; set; }
    public required bool IsNational { get; set; }
    public required int? StateCode { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static HelplineResponse FromHelpline(Helpline helpline)
    {
        return new()
        {
            Id = helpline.Id,
            Name = helpline.Name,
            Number = helpline.Number,
            CategoryCode = helpline.CategoryCode,
            Description = helpline.Description,
            Is24x7 = helpline.Is24x7,
            OpensAt = helpline.OpensAt,
            ClosesAt = helpline.ClosesAt,
            IsTollFree = helpline.IsTollFree,
            IsNational = helpline.IsNational,
            StateCode = helpline.StateCode,
            SourceUrl = helpline.SourceUrl,
            LastVerifiedAt = helpline.LastVerifiedAt
        };
    }
}
