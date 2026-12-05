using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PointsPerGame.Core.Mappings;

namespace PointsPerGame.UI.Blazor.Pages;

[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class HostModel : PageModel
{
    private const string TeamLinkParameter = "team-link";
    private const string TeamLinkCookie = "points-per-game-team-link";

    public TeamLinkDestination TeamLink { get; private set; }

    public IActionResult OnGet()
    {
        if (Request.Query.TryGetValue(TeamLinkParameter, out var value))
        {
            if (ParseTeamLink(value) is { } destination)
            {
                Response.Cookies.Append(TeamLinkCookie, destination.ToString().ToLowerInvariant(), new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    MaxAge = TimeSpan.FromDays(365),
                });
            }

            var query = QueryString.Create(Request.Query.Where(pair =>
                !pair.Key.Equals(TeamLinkParameter, StringComparison.OrdinalIgnoreCase)));
            return LocalRedirect(Request.PathBase.Add(Request.Path).ToUriComponent() + query.ToUriComponent());
        }

        TeamLink = ParseTeamLink(Request.Cookies[TeamLinkCookie]) ?? TeamLinkDestination.Fixtures;
        return Page();
    }

    private static TeamLinkDestination? ParseTeamLink(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "fixtures" => TeamLinkDestination.Fixtures,
        "team" => TeamLinkDestination.Team,
        "results" => TeamLinkDestination.Results,
        _ => null,
    };
}
