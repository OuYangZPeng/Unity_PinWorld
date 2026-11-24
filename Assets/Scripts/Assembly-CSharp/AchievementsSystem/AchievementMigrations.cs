using System.Collections.Generic;

namespace AchievementsSystem
{
	public static class AchievementMigrations
	{
		public static LocalAchievementsFile MigrateIfNeeded(LocalAchievementsFile file, int targetSchemaVersion, IReadOnlyDictionary<string, string> legacyToCurrent)
		{
			return null;
		}
	}
}
