using NUnit.Framework;
using PointsPerGame.Core.Names;
using PointsPerGame.Core.Services;
using Shouldly;

namespace PointsPerGame.UnitTests;

public class TeamCatalogueTests
{
    [Test]
    public void All_Teams_Have_Unique_Names()
    {
        var names = TeamCatalogue.All.Select(team => team.Name).ToArray();

        names.All(name => !string.IsNullOrWhiteSpace(name)).ShouldBeTrue();
        names.Distinct(StringComparer.OrdinalIgnoreCase).Count().ShouldBe(names.Length);
    }

    [Test]
    public void Catalogue_Contains_Clubs_From_All_Supported_Leagues()
    {
        var leagues = TeamCatalogue.All
            .Where(team => team.League.HasValue)
            .Select(team => team.League!.Value)
            .ToHashSet();

        leagues.SetEquals(LeagueLists.AllLeagues).ShouldBeTrue();
        TeamCatalogue.All.Where(team => team.League.HasValue)
            .All(team => !string.IsNullOrWhiteSpace(team.GuardianSlug)).ShouldBeTrue();

        var team = TeamCatalogue.All.Single(team => team.Name == "AC Milan");
        team.League.ShouldBe(TableSelection.SerieA);
        team.PaTeamId.ShouldBe("26368");
        team.GuardianSlug.ShouldBe("acmilan");
        team.CrestUrl.ShouldNotBeNullOrWhiteSpace();
    }

    [Test]
    public void Catalogue_Keeps_The_International_Teams_From_Issue_48()
    {
        var teams = TeamCatalogue.All.Where(team => team.League is null).ToArray();

        teams.Length.ShouldBe(115);
        teams.Single(team => team.Name == "England").GuardianSlug.ShouldBe("england");

        var india = teams.Single(team => team.Name == "India");
        india.PaTeamId.ShouldBe("37332");
        india.GuardianSlug.ShouldBeNull();
    }
}
