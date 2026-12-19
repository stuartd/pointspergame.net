using PointsPerGame.Core.Names;

namespace PointsPerGame.Core.Models;

public sealed record CatalogueTeam(string Name, string? PaTeamId, string? Identifier, TableSelection? League = null)
{
    public string Key => (PaTeamId, Identifier) switch
    {
        ({ } id, _) => $"pa:{id}",
        (_, { } identifier) => $"guardian:{identifier.ToLowerInvariant()}",
        _ => $"name:{(int?)League}:{Name.ToUpperInvariant()}",
    };
}
