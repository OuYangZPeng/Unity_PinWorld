using System.Threading;
using System.Threading.Tasks;

namespace AchievementsSystem
{
	public interface IAchievementLocalStore
	{
		Task<LocalAchievementsFile> LoadAsync(int schemaVersion, CancellationToken ct);

		Task SaveAsync(LocalAchievementsFile file, CancellationToken ct);
	}
}
