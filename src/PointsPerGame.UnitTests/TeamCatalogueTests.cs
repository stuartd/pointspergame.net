using NUnit.Framework;
using PointsPerGame.Core.Models;
using PointsPerGame.Core.Names;
using PointsPerGame.Core.Services;
using Shouldly;

namespace PointsPerGame.UnitTests;

public class TeamCatalogueTests
{
    [Test]
    public void International_Catalogue_Retains_Teams_Without_Guardian_Links()
    {
        var teams = TeamCatalogue.International;

        teams.Count.ShouldBe(115);
        teams.Select(team => team.Key).Distinct().Count().ShouldBe(115);
        teams.Where(team => team.Identifier is null).Select(team => team.Name)
            .ShouldBe(["Grenada", "India", "Nicaragua", "Trinidad and Tobago", "Zimbabwe"]);
        teams.Single(team => team.Name == "India").Key.ShouldBe("pa:37332");
        teams.Single(team => team.Name == "Netherlands").Identifier.ShouldBe("holland");
    }

    [Test]
    public async Task Clubs_Keep_Linkless_Teams_And_Return_Available_Leagues()
    {
        var catalogue = await new TeamCatalogue(new ClubResults()).GetClubsAsync();

        catalogue.HasUnavailableLeagues.ShouldBeTrue();
        var bournemouth = catalogue.Teams.Single(team => team.Name == "Bournemouth");
        bournemouth.Key.ShouldBe("pa:1260");
        bournemouth.Identifier.ShouldBe("bournemouth");
        bournemouth.League.ShouldBe(TableSelection.EnglishPremierLeague);
        var racing = catalogue.Teams.Single(team => team.Name == "Racing Santander");
        racing.Key.ShouldBe("pa:26304");
        racing.Identifier.ShouldBeNull();
        racing.League.ShouldBe(TableSelection.LaLiga);
    }

    [Test]
    public void Clubs_Without_PA_IDs_Or_Links_Can_Be_Distinguished_By_League()
    {
        var englishTeam = new CatalogueTeam("United", null, null, TableSelection.EnglishLeagueOne);
        var scottishTeam = englishTeam with { League = TableSelection.ScottishLeagueOne };

        englishTeam.Key.ShouldNotBe(scottishTeam.Key);
    }

    private sealed class ClubResults : IResultsDataSource
    {
        public ValueTask<IReadOnlyList<TeamResults>> GetResultsAsync(TableSelection tableSelection) =>
            ValueTask.FromResult<IReadOnlyList<TeamResults>>(tableSelection switch
            {
                TableSelection.EnglishPremierLeague =>
                [
                    new()
                    {
                        TeamName = "AFC Bournemouth",
                        TeamCrest = "https://i.guim.co.uk/img/sport/football/crests/1260.png?width=20",
                        TeamUrl = "https://www.theguardian.com/football/bournemouth/fixtures",
                    },
                ],
                TableSelection.LaLiga =>
                [
                    new()
                    {
                        TeamName = "Racing Santander",
                        TeamCrest = "https://i.guim.co.uk/img/sport/football/crests/26304.png?width=20",
                    },
                ],
                TableSelection.ScottishLeagueTwo => throw new HttpRequestException(),
                _ => [],
            });
    }
}
