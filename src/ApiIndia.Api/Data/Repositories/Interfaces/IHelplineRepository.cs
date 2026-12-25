using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Repositories.Filters;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public helplines from the database.</summary>
public interface IHelplineRepository
{
    /// <summary>One page of the helplines that match, and the total number that matched.</summary>
    Task<(List<Helpline> Items, int Total)> GetHelplinesAsync(
        HelplineFilter filter, int skip, int take, CancellationToken cancellationToken);
}
