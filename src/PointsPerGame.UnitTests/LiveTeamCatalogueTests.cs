using NUnit.Framework;
using PointsPerGame.Core.Models;
using PointsPerGame.Core.Names;
using PointsPerGame.Core.Services;
using Shouldly;

namespace PointsPerGame.UnitTests;

public class LiveTeamCatalogueTests
{
    private const string NewClub = "New League Club";
    private const string NewClubCrest = "https://i.guim.co.uk/img/sport/football/crests/12345.png";
    private const string NewClubFixtures = "https://www.theguardian.com/football/new-league-club/fixtures";

    [Test]
    public async Task Current_Tables_Add_New_Clubs_And_Update_Divisions()
    {
        var source = new StubDataSource();
        source.SetResults(TableSelection.EnglishChampionship, new TeamResults { TeamName = "AFC Bournemouth" });
        source.SetResults(TableSelection.EnglishLeagueTwo, new TeamResults
        {
            TeamName = NewClub,
            TeamCrest = NewClubCrest,
            TeamUrl = NewClubFixtures,
        });

        var teams = await new LiveTeamCatalogue(source).GetTeamsAsync();

        teams[NewClub].League.ShouldBe(TableSelection.EnglishLeagueTwo);
        teams[NewClub].CrestUrl.ShouldBe(NewClubCrest);
        teams[NewClub].GuardianSlug.ShouldBe("new-league-club");
        teams["Bournemouth"].League.ShouldBe(TableSelection.EnglishChampionship);
        teams["Bournemouth"].GuardianSlug.ShouldBe(TeamCatalogue.ByName["Bournemouth"].GuardianSlug);
        teams["Bournemouth"].CrestUrl.ShouldBe(TeamCatalogue.ByName["Bournemouth"].CrestUrl);
        teams.ShouldNotContainKey("AFC Bournemouth");
        teams["England"].ShouldBe(TeamCatalogue.ByName["England"]);
    }

    [Test]
    public async Task A_Missing_Team_Can_Refresh_Before_The_Regular_Cache_Expires()
    {
        var source = new StubDataSource();
        var clock = new StubTimeProvider();
        var catalogue = new LiveTeamCatalogue(source, clock);
        var original = await catalogue.GetTeamsAsync();
        source.SetResults(TableSelection.EnglishLeagueTwo, new TeamResults { TeamName = NewClub });

        clock.Advance(TimeSpan.FromMinutes(4));
        (await catalogue.GetTeamsAsync(missingTeam: true)).ShouldBeSameAs(original);

        clock.Advance(TimeSpan.FromMinutes(1));
        (await catalogue.GetTeamsAsync()).ShouldBeSameAs(original);
        var refreshed = await catalogue.GetTeamsAsync(missingTeam: true);
        refreshed[NewClub].League.ShouldBe(TableSelection.EnglishLeagueTwo);
    }

    [Test]
    public async Task Unavailable_Tables_Keep_Their_Last_Known_Teams_And_Can_Be_Retried()
    {
        var source = new StubDataSource();
        var clock = new StubTimeProvider();
        var catalogue = new LiveTeamCatalogue(source, clock);
        source.SetResults(TableSelection.EnglishLeagueTwo, new TeamResults { TeamName = NewClub, TeamUrl = NewClubFixtures });
        var initial = await catalogue.GetTeamsAsync();

        source.UnavailableLeague = TableSelection.EnglishLeagueTwo;
        clock.Advance(TimeSpan.FromHours(1));
        var duringFailure = await catalogue.GetTeamsAsync();
        duringFailure[NewClub].ShouldBe(initial[NewClub]);

        source.UnavailableLeague = null;
        source.SetResults(TableSelection.EnglishLeagueTwo, new TeamResults { TeamName = NewClub, TeamCrest = NewClubCrest });
        clock.Advance(TimeSpan.FromMinutes(5));
        var recovered = await catalogue.GetTeamsAsync();
        recovered[NewClub].CrestUrl.ShouldBe(NewClubCrest);
        recovered[NewClub].GuardianSlug.ShouldBe("new-league-club");
    }

    private sealed class StubDataSource : IResultsDataSource
    {
        private readonly Dictionary<TableSelection, IReadOnlyList<TeamResults>> results = [];

        public TableSelection? UnavailableLeague { get; set; }

        public void SetResults(TableSelection league, params TeamResults[] rows) => results[league] = rows;

        public ValueTask<IReadOnlyList<TeamResults>> GetResultsAsync(TableSelection tableSelection)
        {
            if (tableSelection == UnavailableLeague)
            {
                throw new HttpRequestException("Table unavailable.");
            }

            return ValueTask.FromResult(results.GetValueOrDefault(tableSelection)
                ?? [new TeamResults { TeamName = tableSelection.ToString() }]);
        }
    }

    private sealed class StubTimeProvider : TimeProvider
    {
        private DateTimeOffset utcNow = new(2026, 8, 21, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => utcNow;
        public void Advance(TimeSpan time) => utcNow = utcNow.Add(time);
    }
}
