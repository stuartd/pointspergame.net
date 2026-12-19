namespace PointsPerGame.Core.Models;

/// <summary>
/// Represents a team's result set, as derived from the data source.
/// </summary>
public sealed record TeamResults
{
	public string TeamUrl { get; init; } = string.Empty;
	public string TeamName { get; init; } = string.Empty;
	public string TeamCrest { get; init; } = string.Empty;
	public int Won { get; init; }
	public int Drawn { get; init; }
	public int Lost { get; init; }
	public int GoalsScored { get; init; }
	public int GoalsConceded { get; init; }
	public int Played { get; init; }
	public int Points { get; init; }
	public int PointsDeducted { get; init; }

	public string? PaTeamId
	{
		get
		{
			const string crestPath = "/img/sport/football/crests/";
			if (!Uri.TryCreate(TeamCrest, UriKind.Absolute, out var crest) ||
				!crest.AbsolutePath.StartsWith(crestPath, StringComparison.Ordinal))
			{
				return null;
			}

			var id = Path.GetFileNameWithoutExtension(crest.AbsolutePath);
			return id.Length > 0 && id.All(char.IsAsciiDigit) ? id : null;
		}
	}

	public int GoalDifference => GoalsScored - GoalsConceded;

	public int PointsBeforeDeduction => Points + PointsDeducted;

	public double PointsPerGame => Played == 0 ? 0 : PointsBeforeDeduction / (double)Played;

	public override string ToString() => TeamName;
}
