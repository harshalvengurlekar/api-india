using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Helplines;
using ApiIndia.Api.Data.Repositories.Filters;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class HelplineService : IHelplineService
{
    private readonly IHelplineRepository _helplineRepository;
    private readonly IStateRepository _stateRepository;

    public HelplineService(IHelplineRepository helplineRepository, IStateRepository stateRepository)
    {
        _helplineRepository = helplineRepository;
        _stateRepository = stateRepository;
    }

    public Task<PagedResponse<HelplineResponse>> GetHelplinesAsync(
        PageQuery paging, CancellationToken cancellationToken)
    {
        return GetPageAsync(new HelplineFilter(), paging, cancellationToken);
    }

    public Task<PagedResponse<HelplineResponse>> GetNationalHelplinesAsync(
        PageQuery paging, CancellationToken cancellationToken)
    {
        return GetPageAsync(new HelplineFilter { NationalOnly = true }, paging, cancellationToken);
    }

    public async Task<PagedResponse<HelplineResponse>?> SearchHelplinesAsync(
        HelplineSearchQuery query, CancellationToken cancellationToken)
    {
        if (query.State != null && await _stateRepository.GetStateAsync(query.State.Value, cancellationToken) == null)
        {
            return null;
        }

        var filter = new HelplineFilter
        {
            Name = query.Name,
            StateCode = query.State,
            CategoryCode = query.Category,
            Is24x7 = query.Is24x7,
            OpenFrom = query.OpenFrom,
            OpenTill = query.OpenTill
        };

        return await GetPageAsync(filter, query, cancellationToken);
    }

    private async Task<PagedResponse<HelplineResponse>> GetPageAsync(
        HelplineFilter filter, PageQuery paging, CancellationToken cancellationToken)
    {
        var result = await _helplineRepository.GetHelplinesAsync(
            filter, paging.Skip, paging.PageSize, cancellationToken);
        var helplines = result.Items.Select(x => HelplineResponse.FromHelpline(x)).ToList();

        return PagedResponse<HelplineResponse>.Create(helplines, paging, result.Total);
    }
}
