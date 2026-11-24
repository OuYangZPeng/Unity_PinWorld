using System.Collections.Generic;

namespace AchievementsSystem
{
	public static class AchievementMerge
	{
		public sealed class MergeResult
		{
			public Dictionary<string, AchievementState> mergedByInternalId;

			public List<(AchievementDefinition def, bool unlock, int? progressAbs)> toPushToPlatform;
		}

		public static MergeResult Merge(AchievementsConfig config, IReadOnlyDictionary<string, AchievementDefinition> catalogByInternalId, IReadOnlyDictionary<string, AchievementState> local, IReadOnlyDictionary<string, AchievementState> platform)
		{
			return null;
		}
	}
}
