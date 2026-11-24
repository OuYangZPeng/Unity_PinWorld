using System.Threading;
using System.Threading.Tasks;

namespace AchievementsSystem
{
	public interface IPlatformAchievements
	{
		string PlatformName { get; }

		bool IsAvailable { get; }

		bool SupportsProgress { get; }

		Task InitializeAsync(AchievementsConfig config, CancellationToken ct);

		Task<PlatformAchievementSnapshot> FetchSnapshotAsync(AchievementsConfig config, CancellationToken ct);

		Task UnlockAsync(AchievementDefinition def, CancellationToken ct);

		Task ReportProgressAsync(AchievementDefinition def, int absoluteProgress, CancellationToken ct);

		Task FlushAsync(CancellationToken ct);

		Task ResetAllAchievementsUnsafeAsync(CancellationToken ct);
	}
}
