using NUnit.Framework;
using PointsPerGame.Core.Mappings;
using Shouldly;

namespace PointsPerGame.UnitTests;

public class GuardianTeamLinksTests
{
    [TestCase(TeamLinkDestination.Team, "")]
    [TestCase(TeamLinkDestination.Fixtures, "/fixtures")]
    [TestCase(TeamLinkDestination.Results, "/results")]
    public void ForDestination_Changes_Only_The_Fixtures_Path(TeamLinkDestination destination, string expectedSuffix)
    {
        const string teamUrl = "https://www.theguardian.com/football/arsenal";
        const string queryAndFragment = "?source=table#content";

        var fixturesUrl = GuardianTeamLinks.FixturesForTeam("arsenal");
        GuardianTeamLinks.ForDestination($"{fixturesUrl}{queryAndFragment}", destination)
            .ShouldBe($"{teamUrl}{expectedSuffix}{queryAndFragment}");
    }

    [TestCase("")]
    [TestCase("https://www.theguardian.com/football/match-redirect/123")]
    public void ForDestination_Preserves_Missing_And_Match_Links(string url)
    {
        GuardianTeamLinks.ForDestination(url, TeamLinkDestination.Results).ShouldBe(url);
    }
}
