using System.Threading;
using System.Threading.Tasks;

namespace AchievementsSystem
{
	public sealed class NintendoSwitchPlatformAchievements : IPlatformAchievements
	{
		public string PlatformName => null;

		public bool IsAvailable { get; private set; }

		public bool SupportsProgress => false;

		public Task InitializeAsync(AchievementsConfig config, CancellationToken ct)
		{
			return null;
		}

		public Task<PlatformAchievementSnapshot> FetchSnapshotAsync(AchievementsConfig config, CancellationToken ct)
		{
			return null;
		}

		public Task UnlockAsync(AchievementDefinition def, CancellationToken ct)
		{
			return null;
		}

		public Task ReportProgressAsync(AchievementDefinition def, int absoluteProgress, CancellationToken ct)
		{
			return null;
		}

		public Task FlushAsync(CancellationToken ct)
		{
			return null;
		}

		public Task ResetAllAchievementsUnsafeAsync(CancellationToken ct)
		{
			return null;
		}
	}
}
