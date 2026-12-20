namespace PointsPerGame.Core.Mappings;

public enum TeamLinkDestination
{
    Fixtures,
    Team,
    Results,
}

public static class GuardianTeamLinks
{
    public const string FixturesSuffix = "/fixtures";

    public static string FixturesForTeam(string guardianSlug) =>
        $"https://www.theguardian.com/football/{Uri.EscapeDataString(guardianSlug)}{FixturesSuffix}";

    internal static string? GetSlugFromFixturesUrl(string fixturesUrl)
    {
        if (!Uri.TryCreate(fixturesUrl, UriKind.Absolute, out var uri) ||
            !uri.Host.Equals("www.theguardian.com", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries) is ["football", var slug, "fixtures"]
            && slug.All(character => char.IsAsciiLetterOrDigit(character) || character == '-')
                ? slug
                : null;
    }

    public static string ForDestination(string teamUrl, TeamLinkDestination destination)
    {
        var suffix = destination switch
        {
            TeamLinkDestination.Team => "",
            TeamLinkDestination.Results => "/results",
            _ => FixturesSuffix,
        };

        if (suffix == FixturesSuffix ||
            !Uri.TryCreate(teamUrl, UriKind.Absolute, out var uri) ||
            !uri.AbsolutePath.EndsWith(FixturesSuffix, StringComparison.OrdinalIgnoreCase))
        {
            return teamUrl;
        }

        var builder = new UriBuilder(uri)
        {
            Path = uri.AbsolutePath[..^FixturesSuffix.Length] + suffix,
        };
        return builder.Uri.AbsoluteUri;
    }
}
