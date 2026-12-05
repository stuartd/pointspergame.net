using Microsoft.AspNetCore.WebUtilities;
using PointsPerGame.Core.Mappings;

namespace PointsPerGame.UI.Blazor.Services;

internal static class TableLinkQuery
{
    public const string TeamLinkParameter = "team-link";

    public static TeamLinkDestination? ParseTeamLink(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "fixtures" => TeamLinkDestination.Fixtures,
        "team" => TeamLinkDestination.Team,
        "results" => TeamLinkDestination.Results,
        _ => null,
    };

    public static string AddToUrl(string url, TeamLinkDestination? teamLink, bool? matchPage = null)
    {
        if (matchPage is { } enabled)
        {
            url = QueryHelpers.AddQueryString(url, "match-page", enabled ? "true" : "false");
        }

        return teamLink is { } destination
            ? QueryHelpers.AddQueryString(url, TeamLinkParameter, destination.ToString().ToLowerInvariant())
            : url;
    }
}
