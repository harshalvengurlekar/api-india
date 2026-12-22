using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public states from the database.</summary>
public interface IStateRepository
{
    /// <summary>One page of states, and the total number that matched.</summary>
    Task<(List<State> Items, int Total)> GetStatesAsync(int skip, int take, CancellationToken cancellationToken);

    Task<State?> GetStateAsync(int code, CancellationToken cancellationToken);
}
