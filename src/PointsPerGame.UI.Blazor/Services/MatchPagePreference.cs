using Microsoft.JSInterop;

namespace PointsPerGame.UI.Blazor.Services;

internal static class MatchPagePreference
{
    public static async ValueTask<bool> ResolveAsync(IJSRuntime jsRuntime, bool? requested)
    {
        try
        {
            return await jsRuntime.InvokeAsync<bool>("pointsPerGamePreferences.resolveMatchPage", requested);
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException)
        {
            // The URL still controls the preference when browser storage is unavailable.
        }

        return requested ?? false;
    }
}
