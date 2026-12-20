using PointsPerGame.Core.Mappings;
using PointsPerGame.Core.Models;
using PointsPerGame.Core.Names;
using System.Collections.Frozen;

namespace PointsPerGame.Core.Services;

public sealed class LiveTeamCatalogue(IResultsDataSource dataSource, TimeProvider? timeProvider = null)
{
    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;
    private readonly SemaphoreSlim refreshLock = new(1, 1);
    private IReadOnlyDictionary<string, CatalogueTeam> teams = TeamCatalogue.ByName;
    private DateTimeOffset refreshAfter;
    private DateTimeOffset retryAfter;

    public async Task<IReadOnlyDictionary<string, CatalogueTeam>> GetTeamsAsync(bool missingTeam = false)
    {
        await refreshLock.WaitAsync();
        try
        {
            if (clock.GetUtcNow() < (missingTeam ? retryAfter : refreshAfter))
            {
                return teams;
            }

            var tables = await Task.WhenAll(LeagueLists.AllLeagues.Select(ReadLeagueAsync));
            var updatedTeams = new Dictionary<string, CatalogueTeam>(teams, StringComparer.Ordinal);
            foreach (var (league, rows) in tables)
            {
                foreach (var row in rows)
                {
                    var name = TeamNameAliases.GetTeamDisplayName(row.TeamName);
                    var team = updatedTeams.GetValueOrDefault(name) ?? new CatalogueTeam(name, null, null);
                    updatedTeams[name] = team with
                    {
                        League = league,
                        CrestUrl = string.IsNullOrWhiteSpace(row.TeamCrest) ? team.CrestUrl : row.TeamCrest,
                        GuardianSlug = GuardianTeamLinks.GetSlugFromFixturesUrl(row.TeamUrl) ?? team.GuardianSlug,
                    };
                }
            }

            teams = updatedTeams.ToFrozenDictionary(StringComparer.Ordinal);
            var refreshedAt = clock.GetUtcNow();
            retryAfter = refreshedAt.AddMinutes(5);
            refreshAfter = tables.All(table => table.Rows.Count > 0)
                ? refreshedAt.AddHours(1)
                : retryAfter;
            return teams;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    private async Task<(TableSelection League, IReadOnlyList<TeamResults> Rows)> ReadLeagueAsync(TableSelection league)
    {
        try
        {
            return (league, await dataSource.GetResultsAsync(league));
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidOperationException or OperationCanceledException)
        {
            return (league, []);
        }
    }
}
