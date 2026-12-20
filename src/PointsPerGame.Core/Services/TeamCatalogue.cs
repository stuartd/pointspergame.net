using PointsPerGame.Core.Models;
using PointsPerGame.Core.Names;
using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PointsPerGame.Core.Services;

public static class TeamCatalogue
{
    // Clubs come from Guardian tables and match data. International IDs come from GitHub issue #48.
    // Guardian slugs are matched to the PA team IDs in its competition tables.
    public static IReadOnlyList<CatalogueTeam> All { get; } = LoadTeams();

    public static IReadOnlyDictionary<string, CatalogueTeam> ByName { get; } =
        All.ToFrozenDictionary(team => team.Name, StringComparer.Ordinal);

    private static IReadOnlyList<CatalogueTeam> LoadTeams()
    {
        const string resource = "PointsPerGame.Core.Data.teams.json";
        using var stream = typeof(TeamCatalogue).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException("The team catalogue is missing.");
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter<TableSelection>() },
        };

        var teams = JsonSerializer.Deserialize<CatalogueTeam[]>(stream, options)
            ?? throw new InvalidOperationException("The team catalogue is empty.");
        return Array.AsReadOnly(teams);
    }
}
