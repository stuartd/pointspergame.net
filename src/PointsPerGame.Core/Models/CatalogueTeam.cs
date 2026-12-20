using PointsPerGame.Core.Names;

namespace PointsPerGame.Core.Models;

public sealed record CatalogueTeam(string Name, string? PaTeamId, string? CrestUrl, TableSelection? League = null)
{
    public string? GuardianSlug { get; init; }
}
