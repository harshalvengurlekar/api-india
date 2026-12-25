using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Helplines;

namespace ApiIndia.Api.Services.Interfaces;

public interface IHelplineService
{
    Task<PagedResponse<HelplineResponse>> GetHelplinesAsync(PageQuery paging, CancellationToken cancellationToken);

    Task<PagedResponse<HelplineResponse>> GetNationalHelplinesAsync(
        PageQuery paging, CancellationToken cancellationToken);

    /// <summary>A null result means the requested state does not exist.</summary>
    Task<PagedResponse<HelplineResponse>?> SearchHelplinesAsync(
        HelplineSearchQuery query, CancellationToken cancellationToken);
}
