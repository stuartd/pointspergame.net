using PointsPerGame.Core.Models;
using PointsPerGame.Core.Names;

namespace PointsPerGame.Core.Services;

public sealed record ClubCatalogue(IReadOnlyList<CatalogueTeam> Teams, bool HasUnavailableLeagues);

public sealed class TeamCatalogue(IResultsDataSource dataSource)
{
    public static IReadOnlyList<CatalogueTeam> International => InternationalTeams.All;

    public async Task<ClubCatalogue> GetClubsAsync()
    {
        var leagues = await Task.WhenAll(LeagueLists.AllLeagues.Select(GetLeagueTeamsAsync));
        var clubs = leagues
            .OfType<CatalogueTeam[]>()
            .SelectMany(teams => teams)
            .DistinctBy(team => team.Key)
            .ToArray();
        return new(clubs, leagues.Contains(null));
    }

    private async Task<CatalogueTeam[]?> GetLeagueTeamsAsync(TableSelection league)
    {
        try
        {
            var rows = await dataSource.GetResultsAsync(league);
            return [.. rows.Select(team => new CatalogueTeam(
                TeamNameAliases.GetTeamDisplayName(team.TeamName),
                team.PaTeamId,
                GetGuardianIdentifier(team.TeamUrl),
                league))];
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidOperationException or OperationCanceledException)
        {
            return null;
        }
    }

    private static string? GetGuardianIdentifier(string fixturesUrl)
    {
        if (!Uri.TryCreate(fixturesUrl, UriKind.Absolute, out var uri) ||
            !uri.Host.Equals("www.theguardian.com", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries) is ["football", var identifier, "fixtures"]
            ? identifier
            : null;
    }
}
